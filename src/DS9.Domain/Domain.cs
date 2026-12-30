namespace DS9.Domain;

public sealed record Lesson(string Id,string? Prerequisite);
public sealed class LearningPlan {
 private readonly object gate=new();
 private readonly Dictionary<string,Lesson> lessons=new(StringComparer.OrdinalIgnoreCase);
 private readonly Dictionary<string,HashSet<string>> progress=new(StringComparer.OrdinalIgnoreCase);
 private static string Key(string s){ArgumentException.ThrowIfNullOrWhiteSpace(s);return s.Trim();}
 public void AddLesson(string id,string? prerequisite=null){
  id=Key(id);prerequisite=prerequisite is null?null:Key(prerequisite);
  lock(gate){if(prerequisite is not null&&!lessons.ContainsKey(prerequisite))throw new InvalidOperationException("Prerequisite missing");if(!lessons.TryAdd(id,new(id,prerequisite)))throw new InvalidOperationException("Duplicate lesson");}
 }
 public bool Complete(string learner,string lesson){
  learner=Key(learner);lesson=Key(lesson);
  lock(gate){
   if(!lessons.TryGetValue(lesson,out var item))throw new InvalidOperationException("Unknown lesson");
   if(!progress.TryGetValue(learner,out var completed))completed=new(StringComparer.OrdinalIgnoreCase);
   if(item.Prerequisite is not null&&!completed.Contains(item.Prerequisite))throw new InvalidOperationException("Prerequisite incomplete");
   if(!completed.Add(lesson))return false;progress[learner]=completed;return true;
  }
 }
 public decimal Percent(string learner){lock(gate){if(lessons.Count==0)return 0;return decimal.Round(100m*(progress.TryGetValue(Key(learner),out var done)?done.Count:0)/lessons.Count,2);}}
}
