namespace taskApp.Data {

    public class TaskNode() {
        public int              Id          {get; set;}
        public string           TaskName    {get; set;} = "Новая задача";
        public string?          Description {get; set;} = string.Empty;
        public bool             Chaining    {get; set;} = false;
        public TaskNodeStatus   Status      {get; set;} = TaskNodeStatus.Draft;


        public int?         ParentId {get; set;}
        public TaskNode?    Parent {get; set;}


        public List<TaskNode> SubTasks {get; set;} = [];


        public string OwnerId {get; set;} = null!;
        public AppUser Owner  {get; set;} = null!;
        public void SetOwner(AppUser user) {
            Owner   = user;
            OwnerId = user.Id;
        }


        public List<AppUser> AssignedUsers {get; set;} = [];


        public bool IsGroup() => SubTasks.Count > 0;
        public bool IsRoot()  => Parent is null;

        public static string GetStatusColor(TaskNodeStatus status) => status switch {
            TaskNodeStatus.Draft      => "#CCC",
            TaskNodeStatus.Editing    => "#AAA",
            TaskNodeStatus.Unassigned => "#A9F",
            TaskNodeStatus.InProgress => "#5BF",
            TaskNodeStatus.Paused     => "#FB5",
            TaskNodeStatus.Complete   => "#2B5",
            TaskNodeStatus.Deleted    => "#D54",
            _ => "#CCC"
        };

        public static readonly List<TaskNodeStatus> TaskStatuses = [.. Enum.GetValues(typeof(TaskNodeStatus)).Cast<TaskNodeStatus>()];
    }

    public enum TaskNodeStatus {
        Draft,
        Editing,
        Unassigned,
        InProgress,
        Paused,
        Complete,
        Deleted
    }

}