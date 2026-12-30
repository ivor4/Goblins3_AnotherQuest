using System;
using UnityEngine;

namespace Gob3AQ.VARMAP.Types
{
    /// <summary>
    /// Serializable enum wrapper storing both the numeric enum value (for Unity Inspector dropdown & runtime speed)
    /// and the literal enum member name (for safe reordering/deletion recovery via Editor sync tools).
    /// NOTE: Intentionally does NOT auto-overwrite <see cref="name"/> in ISerializationCallbackReceiver so that
    /// reordering an enum in C# cannot silently clobber the stored literal name before syncing String -> Numeric.
    /// </summary>
    [Serializable]
    public struct SafeEnum<T> : IEquatable<SafeEnum<T>> where T : struct, Enum
    {
        [SerializeField]
        private T value;

        [SerializeField]
        private string name;

        public readonly T Value => value;
        public readonly string Name => name;

        public SafeEnum(T value)
        {
            this.value = value;
            this.name = Enum.GetName(typeof(T), value) ?? string.Empty;
        }

        public SafeEnum(T value, string name)
        {
            this.value = value;
            this.name = name ?? string.Empty;
        }

        public readonly bool IsSynced()
        {
            string expectedName = Enum.GetName(typeof(T), value);
            return !string.IsNullOrEmpty(expectedName) && string.Equals(expectedName, name, StringComparison.Ordinal);
        }

        public static implicit operator T(SafeEnum<T> safeEnum) => safeEnum.value;
        public static implicit operator SafeEnum<T>(T enumValue) => new SafeEnum<T>(enumValue);

        public readonly bool Equals(SafeEnum<T> other)
        {
            return EqualityComparer.Equals(value, other.value);
        }

        public override bool Equals(object obj)
        {
            return obj is SafeEnum<T> other && Equals(other);
        }

        public override int GetHashCode()
        {
            return EqualityComparer.GetHashCode(value);
        }

        public static bool operator ==(SafeEnum<T> left, SafeEnum<T> right) => left.Equals(right);
        public static bool operator !=(SafeEnum<T> left, SafeEnum<T> right) => !left.Equals(right);

        public static bool operator ==(SafeEnum<T> left, T right) => EqualityComparer.Equals(left.value, right);
        public static bool operator !=(SafeEnum<T> left, T right) => !EqualityComparer.Equals(left.value, right);

        public static bool operator ==(T left, SafeEnum<T> right) => EqualityComparer.Equals(left, right.value);
        public static bool operator !=(T left, SafeEnum<T> right) => !EqualityComparer.Equals(left, right.value);

        public override string ToString()
        {
            return value.ToString();
        }

        private static readonly System.Collections.Generic.EqualityComparer<T> EqualityComparer =
            System.Collections.Generic.EqualityComparer<T>.Default;
    }
}
