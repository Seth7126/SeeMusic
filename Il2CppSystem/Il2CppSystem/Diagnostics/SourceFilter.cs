using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000104 RID: 260
	public class SourceFilter : TraceFilter
	{
		// Token: 0x06000DE5 RID: 3557 RVA: 0x00047A8C File Offset: 0x00045C8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 578144, XrefRangeEnd = 578153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SourceFilter(string source)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SourceFilter>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SourceFilter.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DE6 RID: 3558 RVA: 0x00047AF0 File Offset: 0x00045CF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 578153, XrefRangeEnd = 578161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool ShouldTrace(TraceEventCache cache, string source, TraceEventType eventType, int id, string formatOrMessage, Il2CppReferenceArray<Object> args, Object data1, Il2CppReferenceArray<Object> data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cache);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventType;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(formatOrMessage);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data1);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SourceFilter.NativeMethodInfoPtr_ShouldTrace_Public_Virtual_Boolean_TraceEventCache_String_TraceEventType_Int32_String_Il2CppReferenceArray_1_Object_Object_Il2CppReferenceArray_1_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000DE7 RID: 3559 RVA: 0x00047C00 File Offset: 0x00045E00
		// (set) Token: 0x06000DE8 RID: 3560 RVA: 0x00047C4C File Offset: 0x00045E4C
		public unsafe string Source
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SourceFilter.NativeMethodInfoPtr_get_Source_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 578161, XrefRangeEnd = 578169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SourceFilter.NativeMethodInfoPtr_set_Source_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000DE9 RID: 3561 RVA: 0x00047CA8 File Offset: 0x00045EA8
		// Note: this type is marked as 'beforefieldinit'.
		static SourceFilter()
		{
			Il2CppClassPointerStore<SourceFilter>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "SourceFilter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SourceFilter>.NativeClassPtr);
			SourceFilter.NativeFieldInfoPtr_src = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SourceFilter>.NativeClassPtr, "src");
			SourceFilter.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SourceFilter>.NativeClassPtr, 100664985);
			SourceFilter.NativeMethodInfoPtr_ShouldTrace_Public_Virtual_Boolean_TraceEventCache_String_TraceEventType_Int32_String_Il2CppReferenceArray_1_Object_Object_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SourceFilter>.NativeClassPtr, 100664986);
			SourceFilter.NativeMethodInfoPtr_get_Source_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SourceFilter>.NativeClassPtr, 100664987);
			SourceFilter.NativeMethodInfoPtr_set_Source_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SourceFilter>.NativeClassPtr, 100664988);
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x00047A34 File Offset: 0x00045C34
		public SourceFilter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06000DEB RID: 3563 RVA: 0x00047D3C File Offset: 0x00045F3C
		// (set) Token: 0x06000DEC RID: 3564 RVA: 0x00047D65 File Offset: 0x00045F65
		public unsafe string src
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SourceFilter.NativeFieldInfoPtr_src);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SourceFilter.NativeFieldInfoPtr_src), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000AD0 RID: 2768
		private static readonly IntPtr NativeFieldInfoPtr_src;

		// Token: 0x04000AD1 RID: 2769
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000AD2 RID: 2770
		private static readonly IntPtr NativeMethodInfoPtr_ShouldTrace_Public_Virtual_Boolean_TraceEventCache_String_TraceEventType_Int32_String_Il2CppReferenceArray_1_Object_Object_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000AD3 RID: 2771
		private static readonly IntPtr NativeMethodInfoPtr_get_Source_Public_get_String_0;

		// Token: 0x04000AD4 RID: 2772
		private static readonly IntPtr NativeMethodInfoPtr_set_Source_Public_set_Void_String_0;
	}
}
