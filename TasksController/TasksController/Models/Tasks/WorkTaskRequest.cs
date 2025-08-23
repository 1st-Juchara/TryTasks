namespace TasksController.Models.Tasks;

public record WorkTaskRequest(int DriverId, int TypeId, int FacilityFromId, int FacilityToId);
