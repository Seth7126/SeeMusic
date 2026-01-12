using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Bindings
{
	// Token: 0x02000012 RID: 18
	public class NativeTypeAttribute : Attribute
	{
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00002215 File Offset: 0x00000415
		// (set) Token: 0x06000077 RID: 119 RVA: 0x00003A5C File Offset: 0x00001C5C
		public unsafe virtual string Header
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeTypeAttribute.NativeMethodInfoPtr_set_Header_Public_Virtual_Final_New_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00002215 File Offset: 0x00000415
		// (set) Token: 0x06000078 RID: 120 RVA: 0x00003AB8 File Offset: 0x00001CB8
		public unsafe string IntermediateScriptingStructName
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeTypeAttribute.NativeMethodInfoPtr_set_IntermediateScriptingStructName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00002215 File Offset: 0x00000415
		// (set) Token: 0x06000079 RID: 121 RVA: 0x00003B14 File Offset: 0x00001D14
		public unsafe virtual CodegenOptions CodegenOptions
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeTypeAttribute.NativeMethodInfoPtr_set_CodegenOptions_Public_Virtual_Final_New_set_Void_CodegenOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00003B68 File Offset: 0x00001D68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180639, XrefRangeEnd = 1180640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativeTypeAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeTypeAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeTypeAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00003BB4 File Offset: 0x00001DB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180640, XrefRangeEnd = 1180641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativeTypeAttribute(CodegenOptions codegenOptions)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeTypeAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref codegenOptions;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeTypeAttribute.NativeMethodInfoPtr__ctor_Public_Void_CodegenOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00003C14 File Offset: 0x00001E14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180641, XrefRangeEnd = 1180661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativeTypeAttribute(string header)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeTypeAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(header);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeTypeAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00003C78 File Offset: 0x00001E78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180661, XrefRangeEnd = 1180663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativeTypeAttribute(CodegenOptions codegenOptions, string intermediateStructName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeTypeAttribute>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref codegenOptions;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(intermediateStructName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeTypeAttribute.NativeMethodInfoPtr__ctor_Public_Void_CodegenOptions_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00003CF0 File Offset: 0x00001EF0
		// Note: this type is marked as 'beforefieldinit'.
		static NativeTypeAttribute()
		{
			Il2CppClassPointerStore<NativeTypeAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.SharedInternalsModule.dll", "UnityEngine.Bindings", "NativeTypeAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeTypeAttribute>.NativeClassPtr);
			NativeTypeAttribute.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeTypeAttribute>.NativeClassPtr, "<Header>k__BackingField");
			NativeTypeAttribute.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeTypeAttribute>.NativeClassPtr, "<IntermediateScriptingStructName>k__BackingField");
			NativeTypeAttribute.NativeFieldInfoPtr_field_Private_CodegenOptions_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeTypeAttribute>.NativeClassPtr, "<CodegenOptions>k__BackingField");
			NativeTypeAttribute.NativeMethodInfoPtr_set_Header_Public_Virtual_Final_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeTypeAttribute>.NativeClassPtr, 100663334);
			NativeTypeAttribute.NativeMethodInfoPtr_set_IntermediateScriptingStructName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeTypeAttribute>.NativeClassPtr, 100663335);
			NativeTypeAttribute.NativeMethodInfoPtr_set_CodegenOptions_Public_Virtual_Final_New_set_Void_CodegenOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeTypeAttribute>.NativeClassPtr, 100663336);
			NativeTypeAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeTypeAttribute>.NativeClassPtr, 100663337);
			NativeTypeAttribute.NativeMethodInfoPtr__ctor_Public_Void_CodegenOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeTypeAttribute>.NativeClassPtr, 100663338);
			NativeTypeAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeTypeAttribute>.NativeClassPtr, 100663339);
			NativeTypeAttribute.NativeMethodInfoPtr__ctor_Public_Void_CodegenOptions_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeTypeAttribute>.NativeClassPtr, 100663340);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00002160 File Offset: 0x00000360
		public NativeTypeAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00003DE8 File Offset: 0x00001FE8
		// (set) Token: 0x06000081 RID: 129 RVA: 0x00003E11 File Offset: 0x00002011
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeTypeAttribute.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeTypeAttribute.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00003E38 File Offset: 0x00002038
		// (set) Token: 0x06000083 RID: 131 RVA: 0x00003E61 File Offset: 0x00002061
		public unsafe string field_Private_String_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeTypeAttribute.NativeFieldInfoPtr_field_Private_String_1);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeTypeAttribute.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00003E88 File Offset: 0x00002088
		// (set) Token: 0x06000085 RID: 133 RVA: 0x00003EB0 File Offset: 0x000020B0
		public unsafe CodegenOptions field_Private_CodegenOptions_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeTypeAttribute.NativeFieldInfoPtr_field_Private_CodegenOptions_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeTypeAttribute.NativeFieldInfoPtr_field_Private_CodegenOptions_0)) = value;
			}
		}

		// Token: 0x0400003D RID: 61
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x0400003E RID: 62
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

		// Token: 0x0400003F RID: 63
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_CodegenOptions_0;

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeMethodInfoPtr_set_Header_Public_Virtual_Final_New_set_Void_String_0;

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeMethodInfoPtr_set_IntermediateScriptingStructName_Public_set_Void_String_0;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeMethodInfoPtr_set_CodegenOptions_Public_Virtual_Final_New_set_Void_CodegenOptions_0;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CodegenOptions_0;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CodegenOptions_String_0;
	}
}
