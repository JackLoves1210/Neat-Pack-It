var t = System.AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("GameBuilder")).FirstOrDefault(x => x != null);
if (t == null) return "no GameBuilder";
return string.Join(",", t.GetFields(System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public).Where(f => f.Name.StartsWith("LayoutOverrides")).Select(f => f.Name + "=" + ((System.Collections.ICollection)f.GetValue(null)).Count));
