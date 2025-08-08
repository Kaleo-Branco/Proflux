using System;

namespace OrgaySys.Server.Core.Entidade.Utility
{
    public abstract class EntidadeBase<TId> : IEntidadeBase
    {
        public virtual TId Id { get; set; }

        public override bool Equals(object obj)
        {
            return Equals(obj as EntidadeBase<TId>);
        }

        private static bool IsTransient(EntidadeBase<TId> obj)
        {
            if (obj != null)
            {
                return object.Equals(obj.Id, default(TId));
            }

            return false;
        }

        private Type GetUnproxiedType()
        {
            return GetType();
        }

        public virtual bool Equals(EntidadeBase<TId> other)
        {
            if (other == null)
            {
                return false;
            }

            if ((object)this == other)
            {
                return true;
            }

            if (!IsTransient(this) && !IsTransient(other) && object.Equals(Id, other.Id))
            {
                Type unproxiedType = other.GetUnproxiedType();
                Type unproxiedType2 = GetUnproxiedType();
                if (!unproxiedType2.IsAssignableFrom(unproxiedType))
                {
                    return unproxiedType.IsAssignableFrom(unproxiedType2);
                }

                return true;
            }

            return false;
        }

        public override int GetHashCode()
        {
            if (object.Equals(Id, default(TId)))
            {
                return base.GetHashCode();
            }

            return Id.GetHashCode();
        }

        public static bool operator ==(EntidadeBase<TId> x, EntidadeBase<TId> y)
        {
            return object.Equals(x, y);
        }

        public static bool operator !=(EntidadeBase<TId> x, EntidadeBase<TId> y)
        {
            return !(x == y);
        }
    }
}