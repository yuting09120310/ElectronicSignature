namespace ElectronicSignature.ViewModels;

public class LoginViewModel
{
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class FormSchemaField
{
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public bool Required { get; set; }
    public string? Placeholder { get; set; }
    public List<string>? Options { get; set; }
}

public class FormSchema
{
    public string Title { get; set; } = string.Empty;
    public List<FormSchemaField> Fields { get; set; } = new();
}

public class FormDesignerViewModel
{
    public int? FormId { get; set; }
    public string FormName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public FormSchema Schema { get; set; } = new();
    public List<FormStageViewModel> Stages { get; set; } = new();
}

public class FormStageViewModel
{
    public int? Id { get; set; }
    public int StageOrder { get; set; }
    public string? StageName { get; set; }
    public int? ApproverDepartmentId { get; set; }
    public int? ApproverUserId { get; set; }
    public bool IsFinalStage { get; set; }
}

public class FormInstanceViewModel
{
    public int FormId { get; set; }
    public string FormName { get; set; } = string.Empty;
    public Dictionary<string, object> FormData { get; set; } = new();
}

public class ApprovalActionViewModel
{
    public int FormInstanceId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? Comment { get; set; }
    public int? NewApproverUserId { get; set; }
}

public class UserManagementViewModel
{
    public int? Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? Password { get; set; }
    public int? DepartmentId { get; set; }
    public bool IsManager { get; set; }
    public string Role { get; set; } = "User";
    public string? Email { get; set; }
}

public class DepartmentViewModel
{
    public int? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? JurisdictionUnitId { get; set; }
}
