using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblUserInfoLog
{
    public long IntUserLogId { get; set; }

    public long IntUserId { get; set; }

    public string? StrUserName { get; set; }

    public string? StrUserFullName { get; set; }

    public string? StrUserEmail { get; set; }

    public string? StrUserPassword { get; set; }

    public string? StrPhotoPath { get; set; }

    public string? StrEmployeeId { get; set; }

    public string? StrUserMobileNo { get; set; }

    public long? IntNatureOfEmploymentId { get; set; }

    public long? IntUserPositionId { get; set; }

    public long? IntBusinessUnitId { get; set; }

    public long? IntUserDivisionId { get; set; }

    public long? IntUserRoleId { get; set; }

    public long? IntDesignationId { get; set; }

    public long? IntDepartmentId { get; set; }

    public long? IntSectionId { get; set; }

    public long? IntSubSectionId { get; set; }

    public long? IntReportingToId { get; set; }

    public string? StrGender { get; set; }

    public string? StrPresentAddress { get; set; }

    public DateTime? DteDob { get; set; }

    public DateTime? DteDateOfJoining { get; set; }

    public bool? IsStatus { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
