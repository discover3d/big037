using System;

namespace ProjectArchaetech.exceptions {
    public class JsonParseException : Exception {
        private readonly int nErrors;
        private readonly string src;

        public JsonParseException(string src) : base() {
            this.src = src;
            this.nErrors = 0;
        }

        public JsonParseException(string src, string msg) : base(msg) {
            this.src = src;
            this.nErrors = 1;
        }

        private JsonParseException(string src, string msg, int nErrors) : base(msg) {
            this.src = src;
            this.nErrors = nErrors;
        }

        public static JsonParseException operator +(JsonParseException e1, JsonParseException e2) {
            if (e1.src != e2.src) {
                throw new ArgumentException("Cannot merge two JsonParseExceptions with different source files.");
            }
            if (e1.nErrors == 0) {
                return e2;
            }
            return new JsonParseException(e1.src, $"{e1.Message}\n{e2.Message}", e1.nErrors + e2.nErrors);
        }

        public bool IsAnyError() {
            return this.nErrors > 0;
        }

        public override string ToString() {
            return $"{this.nErrors} errors while parsing {this.src}:\n{this.Message}";
        }
    }
}