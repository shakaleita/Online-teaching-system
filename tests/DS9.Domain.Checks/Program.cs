using DS9.Domain;
int passed=0;
void Check(bool ok){if(!ok)throw new Exception("Assertion failed");passed++;}
void Reject(Action a){try{a();}catch(ArgumentException){passed++;return;}catch(InvalidOperationException){passed++;return;}throw new Exception("Expected rejection");}
var p=new LearningPlan();p.AddLesson("intro");p.AddLesson("advanced","intro");Reject(()=>p.AddLesson("missing","unknown"));Reject(()=>p.Complete("L1","advanced"));Check(p.Percent("L1")==0);Check(p.Complete("L1","intro"));Check(!p.Complete("L1","INTRO"));Check(p.Percent("L1")==50);Check(p.Complete("L1","advanced"));Check(p.Percent("L1")==100&&p.Percent("L2")==0);
Console.WriteLine($"PASS: {passed} domain assertions");
