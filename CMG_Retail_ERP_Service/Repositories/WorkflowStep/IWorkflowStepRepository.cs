
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.WorkflowStep.Dto;


namespace CMG_Retail_ERP_Service.Repositories.WorkflowStep
{
    public interface IWorkflowStepRepository
    {
        Task<PagedResponse<IEnumerable<WorkflowStepReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, WorkflowStepFilterDto filter);
        Task<WorkflowStepReadDto> GetByIdAsync(int id);
        Task<WorkflowStepReadDto> CreateAsync(WorkflowStepWriteDto dto);
        Task<WorkflowStepReadDto> UpdateAsync(int id, WorkflowStepUpdateDto dto);

    }
}
