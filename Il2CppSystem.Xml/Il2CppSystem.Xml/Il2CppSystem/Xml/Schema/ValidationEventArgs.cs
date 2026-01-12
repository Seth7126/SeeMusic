using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x020001E7 RID: 487
	public class ValidationEventArgs : EventArgs
	{
		// Token: 0x06002587 RID: 9607 RVA: 0x000CBC34 File Offset: 0x000C9E34
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 540853, RefRangeEnd = 540857, XrefRangeStart = 540848, XrefRangeEnd = 540853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValidationEventArgs(XmlSchemaException ex)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValidationEventArgs>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ex);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidationEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaException_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002588 RID: 9608 RVA: 0x000CBC98 File Offset: 0x000C9E98
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 540862, RefRangeEnd = 540876, XrefRangeStart = 540857, XrefRangeEnd = 540862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValidationEventArgs(XmlSchemaException ex, XmlSeverityType severity)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValidationEventArgs>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ex);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref severity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidationEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaException_XmlSeverityType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000C89 RID: 3209
		// (get) Token: 0x06002589 RID: 9609 RVA: 0x000CBD10 File Offset: 0x000C9F10
		public unsafe XmlSeverityType Severity
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidationEventArgs.NativeMethodInfoPtr_get_Severity_Public_get_XmlSeverityType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000C8A RID: 3210
		// (get) Token: 0x0600258A RID: 9610 RVA: 0x000CBD60 File Offset: 0x000C9F60
		public unsafe XmlSchemaException Exception
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidationEventArgs.NativeMethodInfoPtr_get_Exception_Public_get_XmlSchemaException_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaException>(intPtr3) : null;
			}
		}

		// Token: 0x0600258B RID: 9611 RVA: 0x000CBDB8 File Offset: 0x000C9FB8
		// Note: this type is marked as 'beforefieldinit'.
		static ValidationEventArgs()
		{
			Il2CppClassPointerStore<ValidationEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "ValidationEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ValidationEventArgs>.NativeClassPtr);
			ValidationEventArgs.NativeFieldInfoPtr_ex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidationEventArgs>.NativeClassPtr, "ex");
			ValidationEventArgs.NativeFieldInfoPtr_severity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidationEventArgs>.NativeClassPtr, "severity");
			ValidationEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidationEventArgs>.NativeClassPtr, 100668306);
			ValidationEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaException_XmlSeverityType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidationEventArgs>.NativeClassPtr, 100668307);
			ValidationEventArgs.NativeMethodInfoPtr_get_Severity_Public_get_XmlSeverityType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidationEventArgs>.NativeClassPtr, 100668308);
			ValidationEventArgs.NativeMethodInfoPtr_get_Exception_Public_get_XmlSchemaException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidationEventArgs>.NativeClassPtr, 100668309);
		}

		// Token: 0x0600258C RID: 9612 RVA: 0x0005BA4C File Offset: 0x00059C4C
		public ValidationEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C87 RID: 3207
		// (get) Token: 0x0600258D RID: 9613 RVA: 0x000CBE60 File Offset: 0x000CA060
		// (set) Token: 0x0600258E RID: 9614 RVA: 0x000CBE94 File Offset: 0x000CA094
		public unsafe XmlSchemaException ex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationEventArgs.NativeFieldInfoPtr_ex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaException>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationEventArgs.NativeFieldInfoPtr_ex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C88 RID: 3208
		// (get) Token: 0x0600258F RID: 9615 RVA: 0x000CBEBC File Offset: 0x000CA0BC
		// (set) Token: 0x06002590 RID: 9616 RVA: 0x000CBEE4 File Offset: 0x000CA0E4
		public unsafe XmlSeverityType severity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationEventArgs.NativeFieldInfoPtr_severity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidationEventArgs.NativeFieldInfoPtr_severity)) = value;
			}
		}

		// Token: 0x04001DAB RID: 7595
		private static readonly IntPtr NativeFieldInfoPtr_ex;

		// Token: 0x04001DAC RID: 7596
		private static readonly IntPtr NativeFieldInfoPtr_severity;

		// Token: 0x04001DAD RID: 7597
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaException_0;

		// Token: 0x04001DAE RID: 7598
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaException_XmlSeverityType_0;

		// Token: 0x04001DAF RID: 7599
		private static readonly IntPtr NativeMethodInfoPtr_get_Severity_Public_get_XmlSeverityType_0;

		// Token: 0x04001DB0 RID: 7600
		private static readonly IntPtr NativeMethodInfoPtr_get_Exception_Public_get_XmlSchemaException_0;
	}
}
