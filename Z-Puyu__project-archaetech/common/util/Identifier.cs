using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace ProjectArchaetech.common.util {
    public class Identifier<T> {
        private readonly T @ref;
        private readonly string id;

        public T Ref => @ref;

        public Identifier(T @ref) {
            this.@ref = @ref;
            this.id = Guid.NewGuid().ToString();
        }

        public static bool operator ==(Identifier<T> id1, Identifier<T> id2) {
            return id1?.id == id2?.id;
        }

        public static bool operator !=(Identifier<T> id1, Identifier<T> id2) {
            return id1?.id != id2?.id;
        }

        public override bool Equals(object obj) {
            return obj is Identifier<T> identifier && this.id == identifier.id;
        }

        public override int GetHashCode() {
            return base.GetHashCode();
        }
    }
}