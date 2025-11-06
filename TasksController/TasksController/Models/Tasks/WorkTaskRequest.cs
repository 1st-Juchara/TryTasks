namespace TasksController.Models.Tasks;

public record WorkTaskRequest(int TypeId, int FacilityFromId, int FacilityToId, DateTime deadlineDate);
