// Modified from Xabis' FFXISwitchMon, SourceForge revision 84, on 2026-12-04.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security;
using Microsoft.Win32;

namespace FFXISwitchMon {
   public class Options {
      private readonly RegistryKey key;
      private readonly Dictionary<string, object> values = new(StringComparer.OrdinalIgnoreCase);
      private readonly Dictionary<string, Options> children = new(StringComparer.OrdinalIgnoreCase);

      public Options(string baseKey, Dictionary<string, object> defaults = null)
         : this(TryOpen(() => Registry.CurrentUser.CreateSubKey(baseKey)), defaults) {
      }

      private Options(RegistryKey key, Dictionary<string, object> defaults = null) {
         this.key = key;
         if (defaults != null) {
            foreach (var option in defaults)
               values[option.Key] = option.Value;
         }
         Load();
      }

      public bool CanPersist => key != null;

      // Use the same settings tree for the session if the user's registry is unavailable.
      public Options OpenSubKey(string name) {
         if (!children.TryGetValue(name, out Options options)) {
            options = new Options(TryOpen(() => key?.CreateSubKey(name)));
            children.Add(name, options);
         }
         return options;
      }

      public void RemoveSubKey(string name) {
         key?.DeleteSubKey(name, throwOnMissingSubKey: false);
         children.Remove(name);
      }

      public string[] GetSubKeyNames() =>
         (key?.GetSubKeyNames() ?? Array.Empty<string>())
            .Union(children.Keys, StringComparer.OrdinalIgnoreCase).ToArray();

      public Dictionary<string, object>.Enumerator GetEnumerator() => values.GetEnumerator();

      public void Load() {
         if (key == null)
            return;
         foreach (string name in key.GetValueNames())
            values[name] = key.GetValue(name);
      }

      public void Save() {
         if (key == null)
            return;
         foreach (var option in values)
            key.SetValue(option.Key, option.Value);
      }

      public bool Exists(string name) => values.ContainsKey(name);

      public void Remove(string name) {
         key?.DeleteValue(name, throwOnMissingValue: false);
         values.Remove(name);
      }

      public object this[string name] {
         get => values.GetValueOrDefault(name);
         set => values[name] = value;
      }

      public T GetValue<T>(string name, T defaultValue = default) =>
         values.TryGetValue(name, out object value) && value is T typed ? typed : defaultValue;

      private static RegistryKey TryOpen(Func<RegistryKey> open) {
         try {
            return open();
         } catch (Exception ex) when (ex is UnauthorizedAccessException or SecurityException or IOException) {
            Trace.TraceWarning("Settings registry unavailable: {0}", ex.Message);
            return null;
         }
      }
   }
}
