using DeepSpaceSaga.Client.UI;
using Silk.NET.Core;
using Silk.NET.Input;

namespace DeepSpaceSaga.Client.Tests;

public sealed class WindowCursorTests
{
    [Fact]
    public void ChangingImageReleasesCustomHandleBeforeSettingPixels()
    {
        var cursor = new Cursor();
        var normal = new RawImage(1, 1, new byte[] { 0, 0, 0, 255 });
        var active = new RawImage(1, 1, new byte[] { 255, 255, 255, 255 });

        SkiaWindow.ApplyCursor(cursor, normal);
        Assert.Equal(normal, cursor.Image);
        Assert.Equal(CursorType.Custom, cursor.Type);
        Assert.Equal(0, cursor.HotspotX);
        Assert.Equal(0, cursor.HotspotY);
        for (int i = 0; i < 200; ++i)
        {
            var image = i % 2 == 0 ? active : normal;
            SkiaWindow.ApplyCursor(cursor, image);
            Assert.Equal(image, cursor.Image);
            Assert.Equal(CursorType.Custom, cursor.Type);
        }
        Assert.Equal(200, cursor.Releases);
        Assert.Equal(201, cursor.Writes);
    }

    [Fact]
    public void RepeatedMouseMotionKeepsTheSameHandle()
    {
        var cursor = new Cursor();
        var image = new RawImage(1, 1, new byte[4]);
        for (int i = 0; i < 500; i++)
            SkiaWindow.ApplyCursor(cursor, image);

        Assert.Equal(0, cursor.Releases);
        Assert.Equal(1, cursor.Writes);
    }

    private sealed class Cursor : ICursor
    {
        private RawImage _image;
        private CursorType _type;
        public int Releases { get; private set; }
        public int Writes { get; private set; }
        public CursorType Type
        {
            get => _type;
            set
            {
                if (_type == CursorType.Custom && value == CursorType.Standard) Releases++;
                if (value == CursorType.Custom) Assert.False(_image.Pixels.IsEmpty);
                _type = value;
            }
        }
        public RawImage Image
        {
            get => _image;
            set
            {
                Assert.Equal(CursorType.Standard, Type);
                _image = value;
                Writes++;
            }
        }
        public int HotspotX { get; set; } = 1;
        public int HotspotY { get; set; } = 1;
        public StandardCursor StandardCursor { get; set; }
        public CursorMode CursorMode { get; set; }
        public bool IsConfined { get; set; }
        public bool IsSupported(CursorMode mode) => true;
        public bool IsSupported(StandardCursor standardCursor) => true;
    }
}
