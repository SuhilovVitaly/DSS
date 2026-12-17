using DeepSpaceSaga.Contracts;
using Silk.NET.Input;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    internal ManeuverInputSettings ManeuverInputs { get; }

    private readonly List<Key> _turnAxisKeys = [], _speedAxisKeys = [];
    private bool _speedLatchRequested;
    private (string Owner, string Module, SpeedDirection Direction, bool Latched, string CommandId)? _heldSpeed;

    private string? _pointerAxis;
    private long _pressedAt;
    private bool _pointerHolding;

    internal void BeginAxisPress(string command, long now)
    {
        if (_pointerAxis != null) return;
        _pointerAxis = command;
        _pressedAt = now;
        _pointerHolding = command is ShipEngineCommandTypes.Accelerate or ShipEngineCommandTypes.Brake;
        if (_pointerHolding)
        {
            _speedLatchRequested = false;
            ReconcileManualAxes();
        }
    }

    internal void UpdateAxisPress(long now)
    {
        if (_pointerAxis == null || _pointerHolding || now - _pressedAt < 220) return;
        _pointerHolding = true;
        ReconcileManualAxes();
    }

    internal void EndAxisPress()
    {
        if (_pointerAxis is not { } command) return;
        _pointerAxis = null;
        if (!_pointerHolding) SendEngineCommand(command);
        _pointerHolding = false;
        ReconcileManualAxes();
    }

    private void ClearManualSpeedInput()
    {
        _speedAxisKeys.Clear();
        _heldFullSpeed.Clear();
        _heldSpeed = null;
        _speedLatchRequested = false;
    }

    private void FreezeAxis(bool heading)
    {
        if (heading) { _turnAxisKeys.Clear(); _heldTurn = null; }
        else ClearManualSpeedInput();
        SendEngineCommand(heading ? ShipEngineCommandTypes.MaintainCourse : ShipEngineCommandTypes.MaintainSpeed);
    }

    private bool HandleManualAxisKey(Key key)
    {
        if (ManeuverInputs.FullSpeed.Contains(key))
        {
            if (_heldFullSpeed.Add(key) && _heldFullSpeed.Count == 1)
            {
                _speedAxisKeys.Clear(); _speedLatchRequested = true;
                ReconcileManualAxes();
            }
            return true;
        }
        if (ManeuverInputs.TurnLeft.Contains(key) || ManeuverInputs.TurnRight.Contains(key))
        {
            if (!_turnAxisKeys.Contains(key)) _turnAxisKeys.Add(key);
            ReconcileManualAxes(); return true;
        }
        if (ManeuverInputs.Accelerate.Contains(key) || ManeuverInputs.Brake.Contains(key))
        {
            if (!_speedAxisKeys.Contains(key))
            {
                _speedAxisKeys.Add(key); _speedLatchRequested = false;
                ReconcileManualAxes();
            }
            return true;
        }
        return false;
    }

    private void ReconcileManualAxes()
    {
        if (!_pointerHolding && _turnAxisKeys.Count == 0 && _speedAxisKeys.Count == 0 && !_speedLatchRequested && _heldTurn is null && _heldSpeed is null) return;
        if (_handle is null || _handle.Failure is not null || _buffer.Latest?.Snapshot is not { ActiveDialogue: null } snapshot ||
            snapshot.PlayerShipObjectId is not { } owner) return;
        if (snapshot.Objects.IsDefaultOrEmpty || snapshot.InstalledModules.IsDefaultOrEmpty) return;
        var ship = snapshot.Objects.FirstOrDefault(o => o.ObjectId == owner);
        if (ship is null || ship.IsDocked || ship.IsDestroyed) return;
        var engine = snapshot.InstalledModules.FirstOrDefault(m => m.ModuleId == PlayerEngineModuleId);
        if (!ManeuverEngineReady(engine))
        {
            _heldTurn = null; _heldSpeed = null;
            if (_heldFullSpeed.Count == 0) _speedLatchRequested = false;
            return;
        }
        if (_speedLatchRequested && _heldSpeed is { Latched: true } pending &&
            _buffer.FindCommandResult(pending.CommandId) is { Status: CommandResultStatus.Executed } &&
            !ship.SpeedHoldLatched)
        { _speedLatchRequested = false; _heldSpeed = null; }
        TurnDirection? turn = _turnAxisKeys.Count == 0 ? null : ManeuverInputs.TurnLeft.Contains(_turnAxisKeys[^1]) ? TurnDirection.Left : TurnDirection.Right;
        if (_pointerHolding && _pointerAxis is ShipEngineCommandTypes.TurnLeftStep or ShipEngineCommandTypes.TurnRightStep)
            turn = _pointerAxis == ShipEngineCommandTypes.TurnLeftStep ? TurnDirection.Left : TurnDirection.Right;
        if (_heldTurn?.Direction != turn)
        {
            if (turn is { } direction)
            {
                SendHeldTurn(owner, engine!.ModuleId, direction, true);
            }
            else if (_heldTurn is { } previous)
            {
                _heldTurn = null; SendHeldTurn(previous.Owner, previous.Module, previous.Direction, false);
            }
        }
        SpeedDirection? speed = _speedLatchRequested ? SpeedDirection.Accelerate : _speedAxisKeys.Count == 0 ? null :
            ManeuverInputs.Accelerate.Contains(_speedAxisKeys[^1]) ? SpeedDirection.Accelerate : SpeedDirection.Brake;
        if (_pointerAxis == ShipEngineCommandTypes.Brake) speed = SpeedDirection.Brake;
        if (_pointerAxis == ShipEngineCommandTypes.Accelerate) speed = SpeedDirection.Accelerate;
        if (_heldSpeed?.Direction == speed && (_heldSpeed is null || _heldSpeed.Value.Latched == _speedLatchRequested)) return;
        if (speed is { } speedDirection)
            SendHeldSpeed(owner, engine!.ModuleId, speedDirection, true, _speedLatchRequested);
        else if (_heldSpeed is { } previous)
        {
            _heldSpeed = null; SendHeldSpeed(previous.Owner, previous.Module, previous.Direction, false, false);
        }
    }

    private void SendHeldSpeed(string owner, string module, SpeedDirection direction, bool active, bool latched)
    {
        if (_handle is null) return;
        try
        {
            _maneuverSendTask = _handle.SendSpeedHoldAsync(owner, module, direction, active, latched, out string id).AsTask();
            LastManeuverCommandId = id;
            if (active) _heldSpeed = (owner, module, direction, latched, id);
        }
        catch (Exception) { ManeuverFeedback = ManeuverError("send_failed"); }
    }
}
