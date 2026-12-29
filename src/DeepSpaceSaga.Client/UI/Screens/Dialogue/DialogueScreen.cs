using System.Collections.Immutable;
using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Client.UI.Demo;
using DeepSpaceSaga.Client.UI.Portraits;
using DeepSpaceSaga.Contracts;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.Dialogue;

/// <summary>Snapshot-only dialogue presentation. Commands remain pending until an authoritative acknowledgement.</summary>
internal sealed class DialogueScreen : IScreen
{
    private readonly SnapshotBuffer _buffer;
    private readonly GameSessionHandle? _handle;
    private readonly string _instanceId;
    private DialogueState _state;
    private DockingView? _sight;
    internal DockingView? Sight => _state.Docking is not { } p ? _sight = null :
        _sight?.Permit == p ? _sight : _sight = new(p);
    private DialogueCommand? _sentCommand;
    private string? _ackCode;
    private Task? _sendTask;
    private Task<DemoCampaignResponse>? _radioChoice;
    private OptionalEventSnapshot? Radio => _buffer.Latest?.Snapshot.DemoCampaign?.Story?.OptionalEvents
        .FirstOrDefault(e => e.DialogueId == _state.DialogueDefinitionId);
    private string? _error;
    private LieutenantForm? _form;
    internal DockingView? ActiveSight => StorageActive ? null : Sight;
    internal bool StorageActive => DockSaving || PublicDemoProfile.IsAlpha && _form?.Waiting == true;
    private bool DockSaving => FreeportDock && _sentCommand != null;
    private void RetryDockWrite()
    {
        if (_error == "send_failed" && _sentCommand is { } command) Send(command.Action, command.ChoiceId, command.Docking);
    }
    internal void CancelDiscard() => _form?.Storage.Reset();
    internal bool FreeportDock => _state.DialogueDefinitionId == "freeport";
    internal bool SecurityBriefing => _state.DialogueDefinitionId == "security";
    internal bool EditingProfile => _state is { DialogueDefinitionId: "shuttle", CurrentNodeId: "identity", Frame: not null };
    private LieutenantForm? Form => EditingProfile && _buffer.Latest?.Snapshot.DemoCampaign?.LieutenantOptions is { } catalog
        ? _form ??= new(catalog) : null;
    public void OnTextInput(char c) => Form?.Insert(c.ToString());
    internal void Paste(string? text) => Form?.Insert(text);
    private void Submit(LieutenantForm form)
    {
        if (_handle != null && _buffer.Latest?.Snapshot.DemoCampaign is { } campaign)
            form.Submit(_state.InstanceId, _state.Revision, campaign.Revision,
                command => _handle.ExecuteDemoCampaignAsync(command).AsTask());
    }

    private int _width, _height, _hover = -1, _scroll;
    // Speech field scroll: first visible wrapped line, plus the line counts measured by the last render.
    private int _speechScroll, _speechLineCount, _speechVisibleLines = int.MaxValue;
    private ImmutableArray<string> _visibleSpeechLines = [];
    private SKBitmap? _speakerPortrait, _otherPortrait;
    private SabotageStoryboard? _sabotage;
    private string? Frame => _buffer.Latest?.Snapshot.DemoCampaign?.Aurora?.FrameId is { } id && id == _state.CurrentNodeId ? id : null;
    private BeaconStoryboard? _beacon;
    private SKRect _bubble;
    private static readonly ComicShot DefaultShot = new("solo");
    private ComicShot? Shot => ScenarioResources.Current?.View.Comics.GetValueOrDefault((_state.DialogueDefinitionId, _state.CurrentNodeId))
        ?? (_state.Frame == null ? null : DefaultShot);
    private bool IsComic => !EditingProfile && (_state.Frame != null || Frame != null || Shot != null && !BeaconStoryboard.AppliesTo(_state));
    private int VisibleChoices => IsComic
        ? ComicPanel.RowCapacity(_width, _height) - (_state.CanAbort ? 1 : 0)
        : DialogueLayout.VisibleChoices;
    private int ComicRows => Math.Min(_state.Choices.Length, VisibleChoices) + (_state.CanAbort ? 1 : 0);
    private SKRect PanelRect => IsComic
        ? ComicPanel.Screen(SKRect.Create(ComicPanel.Width, ComicPanel.PanelHeight(_width, _height, ComicRows)), _width, _height)
        : DialogueLayout.Panel(_width, _height);
    private SKRect CancelRect => IsComic ? ComicPanel.ScreenButton(ComicRows - 1, ComicRows, _width, _height)
        : DialogueLayout.Cancel(_width, _height);
    private bool _leavingForMenu, _menuHovered;
    private bool HasMenuButton => _state.CurrentNodeId == "captain" && BeaconStoryboard.AppliesTo(_state);
    private const string DefaultBackground = "background-command-deck.png";
    private SKBitmap? _background;
    private string? _backgroundName;
    private int _speakerVisibleHeight, _otherVisibleHeight;
    private (string? Path, string Person)? _speakerKey, _otherKey;
    internal bool IsPending => _sentCommand is not null && _error != "send_failed";
    internal DialogueState State => _state;
    internal string? Error => _error;
    internal int SpeechScroll => _speechScroll;
    internal int SpeechLineCount => _speechLineCount;
    internal ImmutableArray<string> VisibleSpeechLines => _visibleSpeechLines;
    internal bool SpeechHasMoreAbove => _speechScroll > 0;
    internal bool SpeechHasMoreBelow => _speechScroll + _speechVisibleLines < _speechLineCount;
    private int MaxSpeechScroll => Math.Max(0, _speechLineCount - _speechVisibleLines);
    internal static SKRect SpeechField(int width, int height) => SpeechField(DialogueLayout.Panel(width, height));
    private static SKRect SpeechField(SKRect panel) => new(panel.Left + 410, panel.Top + 155, panel.Left + 990, panel.Top + 435);
    public DialogueScreen(SnapshotBuffer buffer, GameSessionHandle? handle, DialogueState state)
    { _buffer = buffer; _handle = handle; _state = Present(state); _instanceId = state.InstanceId; }
    public void OnActivated() { ActiveSight?.Resume(); _leavingForMenu = false; _menuHovered = false; }
    public void OnDeactivated() { OnInputReset(); ClearArtwork(); }
    public void OnInputReset() => _sight?.Reset();
    public void OnKeyUp(Key key) => _sight?.Up(key);
    public void OnMouseUp(float x, float y) => _sight?.Release();
    public ScreenEvent OnKeyDown(Key key, KeyModifiers modifiers, bool repeat) => repeat && Sight != null ? ScreenEvent.None : OnKeyDown(key);
    private void ClearArtwork()
    {
        _form?.Dispose();
        _form = null;
        _sabotage?.Dispose(); _sabotage = null;
        _beacon?.Dispose(); _beacon = null;
        _speakerPortrait?.Dispose(); _otherPortrait?.Dispose();
        _background?.Dispose(); _background = null; _backgroundName = null;
        _speakerPortrait = null; _otherPortrait = null; _speakerKey = null; _otherKey = null;
    }

    internal ScreenEvent Poll()
    {
        var snapshot = _buffer.Latest?.Snapshot;
        if (snapshot is null) return ScreenEvent.None;
        _form?.Poll();
        if (_form?.Waiting == true) return ScreenEvent.None;
        if (_radioChoice is { IsCompletedSuccessfully: true } reply && !reply.Result.Applied)
        {
            _error = reply.Result.Reason ?? DemoCampaignReasons.Unavailable;
            _sentCommand = null;
            _sendTask = null;
            _radioChoice = null;
        }
        if (_sentCommand is { } sent)
        {
            if (!snapshot.DialogueEvents.IsDefaultOrEmpty)
                _ackCode ??= snapshot.DialogueEvents.LastOrDefault(e => e.CommandId == sent.CommandId)?.EventCode;
            if (_sendTask is { IsFaulted: true } or { IsCanceled: true })
            {
                _ = _sendTask.Exception;
                _sendTask = null;
                _error = "send_failed";
            }
            if (_error == "send_failed" || _sendTask is { IsCompleted: false }) return ScreenEvent.None;
            if (_ackCode is null && snapshot.ActiveDialogue?.InstanceId == _instanceId &&
                snapshot.ActiveDialogue.Revision == _state.Revision) return ScreenEvent.None;
            _error = _ackCode is null or "dialogue_advanced" or "dialogue_completed" or "dialogue_aborted" or "dialogue_duplicate"
                ? null : _ackCode;
            _sentCommand = null;
            _sendTask = null;
            _ackCode = null;
        }
        if (snapshot.ActiveDialogue?.InstanceId != _instanceId) return ScreenEvent.CloseDialogue;
        if (snapshot.ActiveDialogue.Revision != _state.Revision)
        {
            _error = null;
            _sight = null;
            _scroll = _speechScroll = 0;
            _hover = -1;
            if (IsComic || _state.Frame != null) ClearArtwork();
        }
        _state = Present(snapshot.ActiveDialogue);
        return ScreenEvent.None;
    }

    // Preserve the engine's choice identities on the wire. Only the displayed rows differ.
    internal static DialogueState Present(DialogueState frame)
    {
        if (frame is not { DialogueDefinitionId: "freeport", CurrentNodeId: "permit", StationObjectId: "SPC-0002", Docking: null } ||
           frame.Parameters.GetValueOrDefault("sightAuto") != "1" ||
           frame.Choices is not [{ ChoiceId: "accept_fee" } accept, { ChoiceId: "refuse_fee" } refuse]) return frame;
        return frame with
        {
            Choices = [
            accept with {ChoiceId="manual",TextKey="Aurora.Sight.manual"},
            accept with {ChoiceId="auto",TextKey="Aurora.Sight.auto"},refuse]
        };
    }
    private void Send(DialogueAction action, string? choiceId = null, DockRequest? docking = null)
    {
        if (IsPending || _handle is null) return;
        if (FreeportDock && choiceId is "manual" or "auto")
        {
            docking = new(choiceId, null, []);
            choiceId = "accept_fee";
        }
        if (_sentCommand is { } previous && (previous.Action != action || previous.ChoiceId != choiceId || docking != null && docking.Operation != previous.Docking?.Operation)) return;
        _error = null;
        if (FreeportDock) _sight?.Reset();
        _sentCommand ??= new DialogueCommand($"dialogue-cmd-{Guid.NewGuid():N}", action, _instanceId, _state.Revision, choiceId) { Docking = docking };
        try
        {
            if (Radio is { } radio && _handle.DemoCampaign is { } campaign)
                _sendTask = _radioChoice = _handle.ExecuteDemoCampaignAsync(new ChooseDemoEventCommand(_sentCommand.CommandId,
                    campaign.Revision, radio.Id, action == DialogueAction.Abort ? "decline" : choiceId ?? "")).AsTask();
            else _sendTask = _handle.SendDialogueCommandAsync(_sentCommand).AsTask();
        }
        catch (Exception) { _error = "send_failed"; }
    }
    private void Decide(DockRequest decision) => Send(DialogueAction.Choose, decision.Operation == "cancel" ? "refuse_fee" : "accept_fee", decision);
    public ScreenEvent OnKeyDown(Key key)
    {
        if (Poll() == ScreenEvent.CloseDialogue) return ScreenEvent.CloseDialogue;
        if (DockSaving) { if (key == Key.Enter) RetryDockWrite(); return ScreenEvent.None; }
        if (Sight is { } sight)
        {
            if (key == Key.Escape) return ScreenEvent.OpenGameMenu;
            if (!IsPending && sight.Contact != null && key is Key.Number1 or Key.Number2 && sight.Decision(new(450, key == Key.Number1 ? 238 : 300), _error != null) is { } decision) Decide(decision);
            else if (!IsPending) sight.KeyDown(key);
            return ScreenEvent.None;
        }
        if (EditingProfile)
        {
            if (_form is { RetryPending: true } retry && PublicDemoProfile.IsAlpha)
            {
                if (key == Key.Escape && retry.Storage.Confirming) retry.Storage.Back();
                else if (key == Key.Enter && !retry.Storage.Confirming) Submit(retry);
                return ScreenEvent.None;
            }
            if (Form is { } form && form.KeyDown(key)) Submit(form);
            return ScreenEvent.None;
        }
        if (IsComic && !IsPending)
        {
            int index = key switch
            {
                Key.Number1 or Key.Keypad1 => 0,
                Key.Number2 or Key.Keypad2 => 1,
                Key.Number3 or Key.Keypad3 => 2,
                Key.Number4 or Key.Keypad4 => 3,
                Key.Number5 or Key.Keypad5 => 4,
                Key.Number6 or Key.Keypad6 => 5,
                Key.Number7 or Key.Keypad7 => 6,
                Key.Number8 or Key.Keypad8 => 7,
                Key.Number9 or Key.Keypad9 => 8,
                Key.Enter => FreeportDock && _state.Parameters.ContainsKey("sightAuto") ? _hover : Math.Max(0, _hover),
                _ => -1
            };
            if (index >= 0 && index < VisibleChoices && index + _scroll < _state.Choices.Length && Available(_state.Choices[index + _scroll]))
                Send(DialogueAction.Choose, _state.Choices[index + _scroll].ChoiceId);
        }
        if (key == Key.Escape && _state.CanAbort) Send(DialogueAction.Abort);
        else if (key is Key.Up or Key.Down or Key.PageUp or Key.PageDown or Key.Home or Key.End)
        {
            int page = _speechVisibleLines == int.MaxValue ? 1 : Math.Max(1, _speechVisibleLines - 1);
            int target = key switch
            {
                Key.Up => _speechScroll - 1,
                Key.Down => _speechScroll + 1,
                Key.PageUp => _speechScroll - page,
                Key.PageDown => _speechScroll + page,
                Key.Home => 0,
                _ => MaxSpeechScroll,
            };
            _speechScroll = Math.Clamp(target, 0, MaxSpeechScroll);
        }
        return ScreenEvent.None;
    }
    public ScreenEvent OnMouseDown(float x, float y, MouseButton button)
    {
        if (button != MouseButton.Left || _leavingForMenu) return ScreenEvent.None;
        if (DockSaving)
        {
            var retry = DockingView.Point(x, y, _width, _height);
            if (Math.Abs(retry.X) < 230 && Math.Abs(retry.Y) < 22) RetryDockWrite();
            return ScreenEvent.None;
        }
        if (Poll() == ScreenEvent.CloseDialogue) return ScreenEvent.CloseDialogue;
        if (EditingProfile)
        {
            if (_form is { RetryPending: true } retry && PublicDemoProfile.IsAlpha)
                return retry.Storage.Click(x, y, ChapterStoragePrompt.Failed(_handle), () => Submit(retry));
            if (Form is { } form && form.Click(x, y, _width, _height)) Submit(form);
            return ScreenEvent.None;
        }
        if (Sight is { } dock)
        {
            var point = DockingView.Point(x, y, _width, _height);
            if (!IsPending && dock.Decision(point, _error != null) is { } decision) Decide(decision);
            else if (!IsPending) dock.Click(point);
            return ScreenEvent.None;
        }
        if (HasMenuButton && BeaconStoryboard.MenuButton(_width, _height).Contains(x, y))
        {
            if (IsPending) return ScreenEvent.None;
            _leavingForMenu = true;
            return ScreenEvent.MainMenu;
        }
        if (_state.CanAbort && (CancelRect.Contains(x, y) || !PanelRect.Contains(x, y)))
        {
            Send(DialogueAction.Abort);
            return ScreenEvent.None;
        }
        for (int i = 0; i < VisibleChoices && i + _scroll < _state.Choices.Length; i++)
            if (ChoiceRect(i).Contains(x, y) && Available(_state.Choices[i + _scroll]))
                Send(DialogueAction.Choose, _state.Choices[i + _scroll].ChoiceId);
        return ScreenEvent.None;
    }
    public bool OnMouseMove(float x, float y)
    {
        _hover = -1;
        if (DockSaving) return true;
        if (Sight is { } dock) { dock.Move(DockingView.Point(x, y, _width, _height)); return true; }
        _menuHovered = HasMenuButton && BeaconStoryboard.MenuButton(_width, _height).Contains(x, y);
        for (int i = 0; i < VisibleChoices && i + _scroll < _state.Choices.Length; i++)
            if (ChoiceRect(i).Contains(x, y)) _hover = i;
        return !_leavingForMenu && !IsPending && (_menuHovered || _hover >= 0 || _state.CanAbort && CancelRect.Contains(x, y));
    }
    public ScreenEvent OnMouseWheel(float x, float y, float delta)
    {
        if (Sight != null) return ScreenEvent.None;
        if ((IsComic ? _bubble : SpeechField(_width, _height)).Contains(x, y) ||
            IsComic && _state.Choices.Length <= VisibleChoices)
        {
            _speechScroll = Math.Clamp(_speechScroll - Math.Sign(delta), 0, MaxSpeechScroll);
            return ScreenEvent.None;
        }
        _scroll = Math.Clamp(_scroll - Math.Sign(delta), 0, Math.Max(0, _state.Choices.Length - VisibleChoices));
        return ScreenEvent.None;
    }
    private bool Available(DialogueChoiceSnapshot choice) => choice.Enabled && (choice.ChoiceId != "accept" || Radio?.UnavailableReason is null);
    internal SKRect ChoiceRect(int index) => IsComic
        ? ComicPanel.ScreenButton(index, ComicRows, _width, _height)
        : BeaconStoryboard.AppliesTo(_state)
            ? BeaconStoryboard.Button(_state.CurrentNodeId, _width, _height, index)
            : DialogueLayout.Choice(index, _width, _height);
    internal string Text(string key, ImmutableDictionary<string, string>? parameters = null)
    {
        parameters ??= _state.Parameters;
        if (key == "Demo.SensorReport.Intro" && parameters.TryGetValue("sensorBatchId", out var id) &&
            _buffer.Latest?.Snapshot.DemoCampaign?.PendingSensorReport is { } batch && batch.BatchId == id)
            return SensorReportText(batch);
        if (Radio is { } radio && key == radio.MessageKey)
            return OptionalStoryEventsPresentation.Message(radio, id => _buffer.Latest?.Snapshot.Objects.FirstOrDefault(o => o.ObjectId == id)?.DisplayName ?? id);
        if (key == "Aurora.freeport.permit" && parameters.GetValueOrDefault("sightAuto") == "1") return Localization.Get(key) + " " + DockingView.T("choose");
        if (key == "Aurora.freeport.permit" && _buffer.Latest?.Snapshot.DemoCampaign?.Aurora?.Phase == "rescued")
            key = "Aurora.Dock.First";
        string text = Localization.Get(key);
        foreach (var (name, value) in parameters) text = text.Replace("{" + name + "}", value, StringComparison.Ordinal);
        return text;
    }
    internal static string SensorReportText(SensorContactReportBatch batch) =>
        Localization.Get("Demo.SensorReport.Intro") + "\n\n" + string.Join("\n\n", batch.Reports.Select(report =>
        {
            string signatures = string.Join(" + ", report.SignatureTypeIds.Select(type =>
                Localization.Get(type == PirateSignatureTypes.Lair ? "Demo.Pirate.Lair" : "Demo.Pirate.Tancred")));
            string eta = report.EtaRealSecondsAt1X is { } seconds ? string.Format(Localization.Get("Demo.SensorReport.Eta"), seconds)
                : Localization.Get("Demo.SensorReport.NoEta");
            return string.Format(Localization.Get("Demo.SensorReport.Contact"), signatures, report.BearingDegrees,
                report.RangeWorldUnits / 10, report.ApproximateDroneCount, eta);
        })) + "\n\n" + Localization.Get("Demo.SensorReport.Footer");
    private static string ErrorText(string error)
    {
        if (error == TargetBountyReasons.Unavailable) return Localization.Get("Demo.Radio.Gone");
        if (error == DemoCampaignReasons.StaleRevision) return Localization.Get("Demo.Radio.Stale");
        string key = "Dialogue.Error." + error, text = Localization.Get(key);
        return text == key ? Localization.Get("Dialogue.Error.generic") : text;
    }
    private PrisonerSnapshot? ParticipantPrisoner => _buffer.Latest?.Snapshot.DemoCampaign?.Company?.Prisoners?.Prisoners
        .FirstOrDefault(pilot => pilot.Id == _state.ParticipantId);

    private ImmutableArray<CrewMemberSnapshot> Crew => _buffer.Latest?.Snapshot.CarrierOperations?.Crew ?? default;
    private DialogueCrewCaption SpeakerCaption(string? name, string role) => DialogueCrewCaption.For(name, role, Crew);

    internal PrisonerSnapshot? AddressedPrisoner => _state.DialogueDefinitionId == ScenarioResources.Current?.View.Interrogation &&
        _state.PreviousUtterance is null ? ParticipantPrisoner : null;

    private SKBitmap? Portrait(string role, string? path, string person)
    {
        // A previous captain utterance can still carry the standard M4 portrait in an older save.
        if (role == "Captain") path = CharacterPortraits.ResolvePlayerCaptain(path);
        if (role != "Prisoner")
            return DialoguePortraitComposer.Compose(path,
                DialoguePortraitComposer.SexFor(path, role == "Captain" ? PersonSex.Male : PersonSex.Female), person);
        var captive = ParticipantPrisoner;
        if (captive is null) return null;
        using var portraits = new PrisonerPortraits(AppContext.BaseDirectory);
        return portraits.Get(new(captive.SourcePilotId, captive.DisplayName, captive.PortraitAssetId, true, null,
            Captured: true, Gender: captive.Gender))?.Copy();
    }

    public void Render(SKCanvas canvas, int width, int height)
    {
        _width = width; _height = height;
        Poll();
        if (DockSaving)
        {
            canvas.Clear(new SKColor(0xff071422));
            canvas.Save();
            canvas.Translate(width / 2f, height / 2f);
            canvas.Scale(Math.Min(width / 1280f, height / 720f));
            bool failed = _error == "send_failed";
            DockingView.Label(canvas, 0, 0, failed ? "Enter · " + DockingView.T("write") : DockingView.T("pending"), 26, failed ? DockingView.Gold : DockingView.Mint, 460);
            canvas.Restore();
            return;
        }
        if (PublicDemoProfile.IsAlpha && _form is { Waiting: true } saving)
        {
            saving.Storage.Draw(canvas, width, height, "profile", ChapterStoragePrompt.Failed(_handle), saving.Busy);
            return;
        }
        if (Form is { } form)
        {
            form.Draw(canvas, width, height, Text(_state.TextKey));
            return;
        }
        if (Sight is { } sight)
        {
            _speakerPortrait ??= Portrait(_state.SpeakerRole, _state.SpeakerPortraitImage, _state.ParticipantId);

            sight.Draw(canvas, width, height, _speakerPortrait, _state.SpeakerDisplayName ?? _state.ParticipantId, _error);
            if (!IsPending && _error == null && sight.Finish() is { } report) Send(DialogueAction.Choose, "accept_fee", report);
            return;
        }
        if (_state.Frame is { } current)
        {
            DrawFrame(canvas, width, height, current);
            return;
        }
        if (Frame is { } frame && _state.Choices.Length == 1)
        {
            _sabotage ??= new(ScenarioResources.Current!.Copy("asset:sabotage") ?? throw new InvalidDataException("Missing evacuation frames"));
            var captive = ParticipantPrisoner;
            if (frame == "captive" && captive != null) _speakerPortrait ??= Portrait("Prisoner", captive.PortraitAssetId, captive.Id);
            var next = _state.Choices[0];
            Track(_sabotage.Draw(canvas, width, height, frame, _speakerPortrait, frame == "captive" ? captive?.DisplayName : _state.SpeakerDisplayName, Text(_state.TextKey), Text(next.TextKey),
                IsPending || !next.Enabled ? ButtonState.Disabled : _hover == 0 ? ButtonState.Hovered : ButtonState.Normal, _error == null ? null : ErrorText(_error), _speechScroll));
            return;
        }
        if (BeaconStoryboard.AppliesTo(_state))
        {
            _beacon ??= new BeaconStoryboard(_state.DialogueDefinitionId);
            var choice = _state.Choices[0];
            ButtonState ChoiceState(int i) => IsPending || _leavingForMenu || !_state.Choices[i].Enabled
                ? ButtonState.Disabled : _hover == i ? ButtonState.Hovered : ButtonState.Normal;
            var menuState = IsPending || _leavingForMenu ? ButtonState.Disabled :
                _menuHovered ? ButtonState.Hovered : ButtonState.Normal;
            string? captainName = null;
            if (_state.CurrentNodeId == "captain" || BeaconStoryboard.IsProbeConversation(_state.CurrentNodeId))
            {
                var snapshot = _buffer.Latest?.Snapshot;
                string person = snapshot?.PlayerShipObjectId ?? _state.ParticipantId;
                var ship = snapshot?.Objects.FirstOrDefault(o => o.ObjectId == person);
                bool speaking = _state.SpeakerRole == "Captain";
                captainName = speaking ? _state.SpeakerDisplayName : ship?.CaptainDisplayName;
                string? path = speaking ? _state.SpeakerPortraitImage : ship?.CaptainPortraitImage;
                var key = (path, person);
                if (_speakerKey != key)
                {
                    _speakerPortrait?.Dispose();
                    _speakerPortrait = Portrait("Captain", path, person)
                        ?? Portrait("Captain", null, person);
                    _speakerKey = key;
                    _speakerVisibleHeight = VisiblePortraitHeight(_speakerPortrait);
                }
            }
            _beacon.Draw(canvas, width, height, _state, _speakerPortrait, Crew, Text(_state.TextKey),
                Text(choice.TextKey), ChoiceState(0), menuState, _error is null ? null : ErrorText(_error),
                _state.Choices.Length > 1 ? ChoiceState(1) : ButtonState.Disabled, captainName);
            return;
        }
        var panel = DialogueLayout.Panel(width, height);
        var captain = _buffer.Latest?.Snapshot.Objects.FirstOrDefault(o => o.ObjectId == _buffer.Latest.Snapshot.PlayerShipObjectId);
        bool sensorScript = _state.DialogueDefinitionId == ScenarioResources.Current?.View.SensorReport && _state.ParticipantId == "sensor-script";
        string PersonKey(string role) => _state.DialogueDefinitionId == ScenarioResources.Current?.View.SensorReport ? _state.ParticipantId :
            role == "Captain" && captain is not null ? captain.ObjectId :
            $"{_state.StationObjectId}/{_state.ParticipantId}/{role}";
        var speakerPerson = PersonKey(_state.SpeakerRole);
        var speakerKey = (_state.SpeakerPortraitImage, speakerPerson);
        if (_speakerKey != speakerKey)
        {
            _speakerPortrait?.Dispose(); _speakerKey = speakerKey;
            _speakerPortrait = sensorScript ? null : Portrait(_state.SpeakerRole, _state.SpeakerPortraitImage, speakerPerson);
            _speakerVisibleHeight = VisiblePortraitHeight(_speakerPortrait);
        }
        var previous = _state.PreviousUtterance;
        var addressee = AddressedPrisoner;
        string otherRole = previous?.SpeakerRole ?? (addressee is null ? "Captain" : "Prisoner");
        (string? Path, string Person)? otherKey = previous is not null
            ? (previous.SpeakerPortraitImage, PersonKey(previous.SpeakerRole))
            : addressee is not null ? (addressee.PortraitAssetId, PersonKey("Prisoner"))
            : captain is null ? null : (captain.CaptainPortraitImage, captain.ObjectId);
        if (_otherKey != otherKey)
        {
            _otherPortrait?.Dispose();
            _otherKey = otherKey;
            _otherPortrait = otherKey is { } key ? Portrait(otherRole, key.Path, key.Person) : null;
            _otherVisibleHeight = VisiblePortraitHeight(_otherPortrait);
        }
        string backgroundName = _state.PortraitBackground ?? DefaultBackground;
        if (_backgroundName != backgroundName)
        {
            _background?.Dispose();
            _background = _state.PortraitBackground == null && Shot != null
                ? LoadBackground("asset:bridge") ?? LoadBackground(backgroundName) : LoadBackground(backgroundName);
            if (_background is null && backgroundName != DefaultBackground)
                _background = LoadBackground(DefaultBackground);
            _backgroundName = backgroundName;
        }
        var speakerCaption = sensorScript ? new DialogueCrewCaption(Localization.Get("Demo.SensorReport.Script")) :
            SpeakerCaption(_state.SpeakerDisplayName, _state.SpeakerRole);
        var otherCaption = SpeakerCaption(previous is null ? addressee?.DisplayName ?? captain?.CaptainDisplayName :
            previous.SpeakerDisplayName, otherRole);
        if (Shot != null)
        {
            string speechText = Text(_state.TextKey);
            if (previous != null)
                speechText += $"\n\n{otherCaption.Text}\n{Text(previous.TextKey, previous.Parameters)}";
            bool pair = _otherPortrait != null && otherCaption.Text != speakerCaption.Text;
            DrawComic(canvas, width, height, pair ? "duo" : "solo", speakerCaption.Text, otherCaption.Text, speechText, otherRole: pair ? otherRole : null);
            return;
        }
        TabletopStyle.Panel(canvas, panel);
        canvas.DrawText(Localization.Get("Dialogue.Title"), panel.MidX, panel.Top + 60, MenuStyle.TextTitle);
        bool right = ComicPanel.OnRight(_state.SpeakerRole);
        var leftSlot = DialogueLayout.Operator(width, height);
        var rightSlot = DialogueLayout.Captain(width, height);
        DrawPortrait(canvas, right ? rightSlot : leftSlot, _speakerPortrait, _speakerVisibleHeight, speakerCaption, mirror: right);
        DrawPortrait(canvas, right ? leftSlot : rightSlot, _otherPortrait, _otherVisibleHeight, otherCaption, mirror: !right);
        using var paint = new SKPaint { Color = MenuStyle.ColorText, TextSize = 18, Typeface = MenuStyle.TypefaceRegular, IsAntialias = true };
        var speech = SpeechField(panel);
        TabletopStyle.Field(canvas, speech);
        speech.Inflate(-18, -14);
        DrawSpeech(canvas, Text(_state.TextKey), speech, paint, speakerCaption, otherCaption);
        DrawChoices(canvas, width, height, panel, speech);
    }

    private void DrawFrame(SKCanvas canvas, int width, int height, DialogueFrame frame)
    {
        var shot = Shot!;
        _background ??= LoadBackground(frame.Background);
        string? Caption(string name, string role) => role switch
        {
            "ShipLog" => null,
            "Captain" when name == "Marek Havel" => SpeakerCaption(Localization.Get("Dialogue.Name.Marek"), role).Text,
            "Neutral" => Localization.Get("Aurora.Form.Rank"),
            "Player" => new DialogueCrewCaption(name, Localization.Get("Aurora.Form.Rank")).Text,
            _ => SpeakerCaption(name, role).Text
        };
        SKBitmap? Image(string role, string? path, string person) =>
            path?.StartsWith("asset:", StringComparison.Ordinal) == true ? LoadBackground(path) : Portrait(role, path, person);
        if (_speakerKey == null && _state.SpeakerRole is not ("Neutral" or "ShipLog"))
        {
            _speakerKey = (frame.Portrait, frame.ParticipantId);
            _speakerPortrait = Image(_state.SpeakerRole, frame.Portrait, frame.ParticipantId);
        }
        string? other = null;
        if (shot.Listener is { } listener)
        {
            var snapshot = _buffer.Latest?.Snapshot;
            var ship = snapshot?.Objects.FirstOrDefault(o => o.ObjectId == snapshot.PlayerShipObjectId);
            var member = listener.Source == "crew" && !Crew.IsDefaultOrEmpty ? Crew.FirstOrDefault(c => c.Id == listener.Id) : null;
            var (name, path) = listener.Source switch
            {
                "player" => (ship?.CaptainDisplayName, ship?.CaptainPortraitImage),
                "prisoner" => (ParticipantPrisoner?.DisplayName, ParticipantPrisoner?.PortraitAssetId),
                "crew" => (member?.DisplayName, member?.PortraitAssetId),
                _ => (listener.Name, listener.Portrait)
            };
            if (name != null)
            {
                other = Caption(name, listener.Role);
                _otherPortrait ??= Image(listener.Role, path ?? listener.Portrait, listener.Id);
            }
        }
        DrawComic(canvas, width, height, shot.Layout == "duo" && other == null ? "solo" : shot.Layout,
            Caption(frame.Caption, _state.SpeakerRole), other, Text(frame.TextKey),
            shot.ListenerTextKey is { } key ? Text(key) : null, other == null ? null : shot.Listener?.Role);
    }

    private void Track(ComicPanel.Page page)
    {
        _bubble = page.Bubble;
        _speechScroll = page.Offset;
        _speechVisibleLines = page.Count;
        _speechLineCount = page.Lines.Length;
        _visibleSpeechLines = page.Lines.Skip(page.Offset).Take(page.Count).ToImmutableArray();
    }

    private void DrawComic(SKCanvas canvas, int width, int height, string layout, string? name, string? other, string speech, string? reply = null, string? otherRole = null)
    {
        _scroll = Math.Min(_scroll, Math.Max(0, _state.Choices.Length - VisibleChoices));
        var answers = new ComicPanel.Answer[ComicRows];
        string? status = _error == null ? null : ErrorText(_error);
        if (!IsPending && _state.Choices.Any(c => c.TextKey == "Aurora.ambush.collapse.launch") &&
            ScenarioResources.Current?.View.Owner is { ScenarioId: "aurora", StoryVersion: 2 })
            status ??= Localization.Get("Aurora.Alpha.ambush.stakes");
        for (int i = 0; i < VisibleChoices && i + _scroll < _state.Choices.Length; i++)
        {
            var choice = _state.Choices[i + _scroll];
            var label = Text(choice.TextKey);
            if (choice.DisabledReasonKey is { } reason) label += " — " + ErrorText(reason);
            answers[i] = new(_state.Choices.Length > 1 ? $"{i + 1}. {label}" : label, IsPending || !Available(choice), i == _hover);
        }
        if (_state.CanAbort) answers[^1] = new(Localization.Get("Dialogue.Cancel"), IsPending);
        if (_state.Choices.Length > VisibleChoices)
            status ??= $"↕  {_scroll + 1}–{_scroll + VisibleChoices} / {_state.Choices.Length}";
        Track(ComicPanel.Draw(canvas, width, height, layout, _background, new(_speakerPortrait, name, _state.SpeakerRole, _state.Frame?.ParticipantId),
            new(_otherPortrait, other, otherRole, Shot?.Listener?.Id), speech, _speechScroll, answers, status, reply: reply,
            backgroundId: _state.Frame?.Background ?? _state.PortraitBackground ?? "asset:bridge"));
    }

    private void DrawChoices(SKCanvas canvas, int width, int height, SKRect panel, SKRect speech)
    {
        for (int i = 0; i < VisibleChoices && i + _scroll < _state.Choices.Length; i++)
        {
            var choice = _state.Choices[i + _scroll];
            var rect = DialogueLayout.Choice(i, width, height);
            string label = Text(choice.TextKey);
            GenericButtonTypeA.Draw(canvas, rect, label, !choice.Enabled || IsPending || choice.ChoiceId == "accept" && Radio?.UnavailableReason is not null ? ButtonState.Disabled : _hover == i ? ButtonState.Hovered : ButtonState.Normal);
            if (choice.DisabledReasonKey is { } reason)
            {
                using var reasonPaint = MenuStyle.TextStatus.Clone();
                reasonPaint.Color = TabletopStyle.Danger;
                TabletopStyle.Label(canvas, new(rect.Left, rect.Bottom, rect.Right, rect.Bottom + 16),
                    ErrorText(reason), reasonPaint);
            }
        }
        if (_error is { } error)
        {
            using var errorPaint = MenuStyle.TextStatus.Clone();
            errorPaint.Color = TabletopStyle.Danger;
            TabletopStyle.Label(canvas, new(speech.Left, panel.Top + 697, speech.Right, panel.Top + 722),
                ErrorText(error), errorPaint);
        }
        if (_state.CanAbort) GenericButtonTypeA.Draw(canvas, DialogueLayout.Cancel(width, height), Localization.Get("Dialogue.Cancel"), IsPending ? ButtonState.Disabled : ButtonState.Normal);
    }
    private static int VisiblePortraitHeight(SKBitmap? image)
    {
        if (image is null) return 0;
        // Ignore near-transparent export fringes when finding the bottom of the costume.
        for (int y = image.Height - 1; y >= 0; y--)
            for (int x = 0; x < image.Width; x++)
                if (image.GetPixel(x, y).Alpha > 16) return y + 1;
        return 0;
    }

    private static SKBitmap? LoadBackground(string name)
    {
        if (name.StartsWith("asset:", StringComparison.Ordinal)) return ScenarioResources.Current?.Copy(name);
        if (!name.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
            name.IndexOfAny(['/', '\\', ':']) >= 0 || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            return null;
        string path = Path.Combine(AppContext.BaseDirectory, "Images", "Persons", "Background", name);
        return File.Exists(path) ? SKBitmap.Decode(path) : null;
    }

    private void DrawPortrait(SKCanvas canvas, SKRect rect, SKBitmap? image, int visibleHeight, DialogueCrewCaption caption, bool mirror = false)
    {
        TabletopStyle.Field(canvas, rect);
        var interior = rect;
        interior.Inflate(-2, -2);
        if (_background is not null)
        {
            var crop = SKRect.Create(_background.Width, _background.Height).AspectFit(interior.Size);
            canvas.DrawBitmap(_background, crop, interior);
        }
        if (image is not null && visibleHeight > 0)
        {
            var content = rect;
            content.Inflate(-4, -4);
            float scale = Math.Min(content.Width / image.Width, content.Height / image.Height);
            var size = new SKSize(image.Width * scale, image.Height * scale);
            float floor = interior.Bottom;
            float top = floor - MathF.Round(visibleHeight * scale);
            canvas.Save();
            canvas.ClipRect(new SKRect(content.Left, content.Top, content.Right, floor));
            if (mirror) canvas.Scale(-1, 1, content.MidX, content.MidY);
            canvas.DrawBitmap(image, SKRect.Create(content.MidX - size.Width / 2, top, size.Width, size.Height));
            canvas.Restore();
        }
        if (caption.Text is not null)
            TabletopStyle.Label(canvas, new(rect.Left, rect.Bottom + 5, rect.Right, rect.Bottom + 35),
                caption.Fit(rect.Width, MenuStyle.TextButton), MenuStyle.TextButton);
    }

    /// <summary>Draws only whole lines (descenders included) from the scroll offset and marks hidden text above/below.</summary>
    private void DrawSpeech(SKCanvas canvas, string text, SKRect bounds, SKPaint paint, DialogueCrewCaption speaker, DialogueCrewCaption listener)
    {
        var previous = _state.PreviousUtterance;
        var lines = ControlText.Wrap(previous is null ? text : $"{speaker.Text}\n{text}", bounds.Width, paint);
        int currentLineCount = lines.Length;
        if (previous is not null)
        {
            string earlier = $"{listener.Text}\n{Text(previous.TextKey, previous.Parameters)}";
            lines = lines.Add(string.Empty).AddRange(ControlText.Wrap(earlier, bounds.Width, paint));
        }
        using var earlierPaint = paint.Clone();
        earlierPaint.Color = paint.Color.WithAlpha(185);
        var metrics = paint.FontMetrics;
        float lineHeight = Math.Max(27, paint.FontSpacing);
        float firstLineHeight = metrics.Descent - metrics.Ascent;
        _speechLineCount = lines.Length;
        _speechVisibleLines = Math.Max(1, 1 + (int)Math.Floor((bounds.Height - firstLineHeight) / lineHeight));
        _speechScroll = Math.Clamp(_speechScroll, 0, MaxSpeechScroll);
        var visible = ImmutableArray.CreateBuilder<string>();
        float y = bounds.Top - metrics.Ascent;
        canvas.Save();
        canvas.ClipRect(bounds);
        for (int i = _speechScroll; i < lines.Length && visible.Count < _speechVisibleLines; i++)
        {
            canvas.DrawText(lines[i], bounds.Left, y, i < currentLineCount ? paint : earlierPaint);
            visible.Add(lines[i]);
            y += lineHeight;
        }
        canvas.Restore();
        _visibleSpeechLines = visible.ToImmutable();
        // Overflow markers sit in the field padding, outside the text clip, at the right edge.
        if (SpeechHasMoreAbove) DrawMarker(canvas, bounds.Right - 6, bounds.Top - 11, bounds.Top - 3, paint.Color);
        if (SpeechHasMoreBelow) DrawMarker(canvas, bounds.Right - 6, bounds.Bottom + 11, bounds.Bottom + 3, paint.Color);
    }
    private static void DrawMarker(SKCanvas canvas, float midX, float tipY, float baseY, SKColor color)
    {
        using var path = new SKPath();
        path.MoveTo(midX - 6, baseY);
        path.LineTo(midX + 6, baseY);
        path.LineTo(midX, tipY);
        path.Close();
        using var fill = new SKPaint { Color = color, IsAntialias = true, Style = SKPaintStyle.Fill };
        canvas.DrawPath(path, fill);
    }
}
