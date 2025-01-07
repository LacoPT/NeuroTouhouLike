using System.Numerics;
using Raylib_cs;

namespace NeuroTouhouLike
{
    /// <summary>
    /// Extension methods for the Raylib's `Rectangle` class.
    /// </summary>
    public static class RectangleExtensions
    {
        /// <summary>
        /// An alias for <see cref="Position"/> to be used in contexts where it makes sense
        /// for it to be juxtaposed with <see cref="BottomRightCorner"/>.
        /// </summary>
        public static Vector2 TopLeftCorner(this Rectangle rect) => rect.Position;

        /// <summary>
        /// Returns the position of the bottom right corner of the rectangle.
        /// <code>
        ///   new Rectangle(10, 10, 90, 90).BottomRightCorner() // returns Vector2(100, 100)
        /// </code>
        /// </summary>
        public static Vector2 BottomRightCorner(this Rectangle rect) => rect.Position + rect.Size;

        /// <summary>
        /// Returns a <see cref="Rectangle"/> equivalent to this rectangle, with its width and
        /// height modified to be non-negative values, and with its position being the top-left
        /// corner of the rectangle.
        /// <code>
        ///   var rect = new Rectangle(25, 25, -100, -50);
        ///   var absolute = rect.Abs(); // absolute is Rectangle(-75, -25, 100, 50)
        /// </code>
        /// </summary>
        public static Rectangle Abs(this Rectangle rect) => new(
            new(
              MathF.Min(rect.Position.X, rect.BottomRightCorner().X),
              MathF.Min(rect.Position.Y, rect.BottomRightCorner().Y)
            ),
            new(MathF.Abs(rect.Size.X), MathF.Abs(rect.Size.Y))
        );

        /// <summary>
        /// Returns a copy of this rectangle extended on all sides by the given amount.
        /// A negative amount shrinks the rectangle instead.
        /// <code>
        ///   var a = new Rectangle(4, 4, 8, 8).Grow(4); // a is Rectangle(0, 0, 16, 16)
        ///   var b = new Rectangle(0, 0, 8, 4).Grow(2); // b is Rectangle(-2, -2, 12, 8)
        /// </code>
        /// </summary>
        public static Rectangle Grow(this Rectangle rect, float amount) => new(
            rect.Position - new Vector2(amount, amount),
            rect.Size + (new Vector2(amount, amount) * 2f)
        );

        /// <summary>
        /// Returns the center point of the rectangle.
        /// </summary>
        public static Vector2 GetCenter(this Rectangle rect) =>
            rect.Position + (rect.Size / 2f);

        /// <summary>
        /// Returns <c>true</c> if the rectangle contains the given point.
        /// By convention, points on the right and bottom edges are not included.
        /// Note: This method is not reliable for <see cref="Rectangle"/> with a negative size.
        /// Use <see cref="Abs"/> first to get a valid rectangle.
        /// </summary>
        public static bool HasPoint(this Rectangle rect, Vector2 point) =>
          rect.X <= point.X && point.X < rect.BottomRightCorner().X &&
          rect.Y <= point.Y && point.Y < rect.BottomRightCorner().Y;

        /// <summary>
        /// Returns a new vector with all components clamped between the edges of this rectangle.
        /// </summary>
        public static Vector2 ClampPoint(this Rectangle rect, Vector2 point) =>
          Vector2.Clamp(point, rect.TopLeftCorner(), rect.BottomRightCorner());
    }
}
