using System;
using System.Collections.Generic;
using Godot;

namespace ProjectArchaetech.ui {
	public partial class DynamicLabel : Label {
		private static readonly Func<dynamic, string> defaultParser = (dynamic data) => {
			if (data is IDictionary<dynamic, dynamic>) {
				string parsedText = "";
				foreach (KeyValuePair<dynamic, dynamic> pair in data) {
					parsedText += $"{pair.Key}: {pair.Value}\n";
				}
				return parsedText;
			} 
			if (data is IEnumerable<dynamic>) {
				return string.Join(", ", data);
			}
			return data.ToString();
		};
		private Func<dynamic, string> parser;

		public Func<dynamic, string> Parser { set => parser = value; }

		public override void _Ready() {
			this.parser ??= DynamicLabel.defaultParser;
		}

		public void Update(dynamic data, Func<dynamic, string> alternateParser = null) {
			if (alternateParser != null) {
				this.Text = alternateParser(data);
			} else {
				this.Text = this.parser(data);
			}
		}

		public void Clear() {
			this.Text = "";
		}
	}
}
