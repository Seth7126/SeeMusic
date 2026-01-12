using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace AudioSynthesis.Bank.Descriptors
{
	// Token: 0x02000047 RID: 71
	public class CustomDescriptor : Object
	{
		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000362 RID: 866 RVA: 0x000101FC File Offset: 0x0000E3FC
		public unsafe string ID
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomDescriptor.NativeMethodInfoPtr_get_ID_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000363 RID: 867 RVA: 0x00010248 File Offset: 0x0000E448
		public unsafe Il2CppReferenceArray<Object> Objects
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomDescriptor.NativeMethodInfoPtr_get_Objects_Public_get_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06000364 RID: 868 RVA: 0x000102A0 File Offset: 0x0000E4A0
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 424026, RefRangeEnd = 424048, XrefRangeStart = 424026, XrefRangeEnd = 424048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CustomDescriptor(string id, int size)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CustomDescriptor>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomDescriptor.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000365 RID: 869 RVA: 0x00010318 File Offset: 0x0000E518
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1126466, RefRangeEnd = 1126467, XrefRangeStart = 1126424, XrefRangeEnd = 1126466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int Read(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomDescriptor.NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000366 RID: 870 RVA: 0x00010380 File Offset: 0x0000E580
		// Note: this type is marked as 'beforefieldinit'.
		static CustomDescriptor()
		{
			Il2CppClassPointerStore<CustomDescriptor>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Bank.Descriptors", "CustomDescriptor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CustomDescriptor>.NativeClassPtr);
			CustomDescriptor.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CustomDescriptor>.NativeClassPtr, "id");
			CustomDescriptor.NativeFieldInfoPtr_size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CustomDescriptor>.NativeClassPtr, "size");
			CustomDescriptor.NativeFieldInfoPtr_objs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CustomDescriptor>.NativeClassPtr, "objs");
			CustomDescriptor.NativeMethodInfoPtr_get_ID_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomDescriptor>.NativeClassPtr, 100663557);
			CustomDescriptor.NativeMethodInfoPtr_get_Objects_Public_get_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomDescriptor>.NativeClassPtr, 100663558);
			CustomDescriptor.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomDescriptor>.NativeClassPtr, 100663559);
			CustomDescriptor.NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomDescriptor>.NativeClassPtr, 100663560);
		}

		// Token: 0x06000367 RID: 871 RVA: 0x0000245C File Offset: 0x0000065C
		public CustomDescriptor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000368 RID: 872 RVA: 0x0001043C File Offset: 0x0000E63C
		// (set) Token: 0x06000369 RID: 873 RVA: 0x00010465 File Offset: 0x0000E665
		public unsafe string id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomDescriptor.NativeFieldInfoPtr_id);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomDescriptor.NativeFieldInfoPtr_id), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600036A RID: 874 RVA: 0x0001048C File Offset: 0x0000E68C
		// (set) Token: 0x0600036B RID: 875 RVA: 0x000104B4 File Offset: 0x0000E6B4
		public unsafe int size
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomDescriptor.NativeFieldInfoPtr_size);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomDescriptor.NativeFieldInfoPtr_size)) = value;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x0600036C RID: 876 RVA: 0x000104D8 File Offset: 0x0000E6D8
		// (set) Token: 0x0600036D RID: 877 RVA: 0x0001050C File Offset: 0x0000E70C
		public unsafe Il2CppReferenceArray<Object> objs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomDescriptor.NativeFieldInfoPtr_objs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomDescriptor.NativeFieldInfoPtr_objs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040002D7 RID: 727
		private static readonly IntPtr NativeFieldInfoPtr_id;

		// Token: 0x040002D8 RID: 728
		private static readonly IntPtr NativeFieldInfoPtr_size;

		// Token: 0x040002D9 RID: 729
		private static readonly IntPtr NativeFieldInfoPtr_objs;

		// Token: 0x040002DA RID: 730
		private static readonly IntPtr NativeMethodInfoPtr_get_ID_Public_get_String_0;

		// Token: 0x040002DB RID: 731
		private static readonly IntPtr NativeMethodInfoPtr_get_Objects_Public_get_Il2CppReferenceArray_1_Object_0;

		// Token: 0x040002DC RID: 732
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0;

		// Token: 0x040002DD RID: 733
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Int32_BinaryReader_0;
	}
}
