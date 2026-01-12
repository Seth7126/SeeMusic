using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004BF RID: 1215
	public sealed class ValueTypeFixupInfo : Object
	{
		// Token: 0x06003AAA RID: 15018 RVA: 0x00143B64 File Offset: 0x00141D64
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1327157, RefRangeEnd = 1327160, XrefRangeStart = 1327126, XrefRangeEnd = 1327157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueTypeFixupInfo(long containerID, FieldInfo member, Il2CppStructArray<int> parentIndex)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValueTypeFixupInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref containerID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentIndex);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTypeFixupInfo.NativeMethodInfoPtr__ctor_Public_Void_Int64_FieldInfo_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x06003AAB RID: 15019 RVA: 0x00143BF4 File Offset: 0x00141DF4
		public unsafe long ContainerID
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTypeFixupInfo.NativeMethodInfoPtr_get_ContainerID_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000D85 RID: 3461
		// (get) Token: 0x06003AAC RID: 15020 RVA: 0x00143C44 File Offset: 0x00141E44
		public unsafe FieldInfo ParentField
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTypeFixupInfo.NativeMethodInfoPtr_get_ParentField_Public_get_FieldInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FieldInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17000D86 RID: 3462
		// (get) Token: 0x06003AAD RID: 15021 RVA: 0x00143C9C File Offset: 0x00141E9C
		public unsafe Il2CppStructArray<int> ParentIndex
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTypeFixupInfo.NativeMethodInfoPtr_get_ParentIndex_Public_get_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
			}
		}

		// Token: 0x06003AAE RID: 15022 RVA: 0x00143CF4 File Offset: 0x00141EF4
		// Note: this type is marked as 'beforefieldinit'.
		static ValueTypeFixupInfo()
		{
			Il2CppClassPointerStore<ValueTypeFixupInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "ValueTypeFixupInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ValueTypeFixupInfo>.NativeClassPtr);
			ValueTypeFixupInfo.NativeFieldInfoPtr__containerID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueTypeFixupInfo>.NativeClassPtr, "_containerID");
			ValueTypeFixupInfo.NativeFieldInfoPtr__parentField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueTypeFixupInfo>.NativeClassPtr, "_parentField");
			ValueTypeFixupInfo.NativeFieldInfoPtr__parentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueTypeFixupInfo>.NativeClassPtr, "_parentIndex");
			ValueTypeFixupInfo.NativeMethodInfoPtr__ctor_Public_Void_Int64_FieldInfo_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTypeFixupInfo>.NativeClassPtr, 100671403);
			ValueTypeFixupInfo.NativeMethodInfoPtr_get_ContainerID_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTypeFixupInfo>.NativeClassPtr, 100671404);
			ValueTypeFixupInfo.NativeMethodInfoPtr_get_ParentField_Public_get_FieldInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTypeFixupInfo>.NativeClassPtr, 100671405);
			ValueTypeFixupInfo.NativeMethodInfoPtr_get_ParentIndex_Public_get_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTypeFixupInfo>.NativeClassPtr, 100671406);
		}

		// Token: 0x06003AAF RID: 15023 RVA: 0x0000215C File Offset: 0x0000035C
		public ValueTypeFixupInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D81 RID: 3457
		// (get) Token: 0x06003AB0 RID: 15024 RVA: 0x00143DB0 File Offset: 0x00141FB0
		// (set) Token: 0x06003AB1 RID: 15025 RVA: 0x00143DD8 File Offset: 0x00141FD8
		public unsafe long _containerID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTypeFixupInfo.NativeFieldInfoPtr__containerID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTypeFixupInfo.NativeFieldInfoPtr__containerID)) = value;
			}
		}

		// Token: 0x17000D82 RID: 3458
		// (get) Token: 0x06003AB2 RID: 15026 RVA: 0x00143DFC File Offset: 0x00141FFC
		// (set) Token: 0x06003AB3 RID: 15027 RVA: 0x00143E30 File Offset: 0x00142030
		public unsafe FieldInfo _parentField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTypeFixupInfo.NativeFieldInfoPtr__parentField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FieldInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTypeFixupInfo.NativeFieldInfoPtr__parentField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D83 RID: 3459
		// (get) Token: 0x06003AB4 RID: 15028 RVA: 0x00143E58 File Offset: 0x00142058
		// (set) Token: 0x06003AB5 RID: 15029 RVA: 0x00143E8C File Offset: 0x0014208C
		public unsafe Il2CppStructArray<int> _parentIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTypeFixupInfo.NativeFieldInfoPtr__parentIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTypeFixupInfo.NativeFieldInfoPtr__parentIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040031D9 RID: 12761
		private static readonly IntPtr NativeFieldInfoPtr__containerID;

		// Token: 0x040031DA RID: 12762
		private static readonly IntPtr NativeFieldInfoPtr__parentField;

		// Token: 0x040031DB RID: 12763
		private static readonly IntPtr NativeFieldInfoPtr__parentIndex;

		// Token: 0x040031DC RID: 12764
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_FieldInfo_Il2CppStructArray_1_Int32_0;

		// Token: 0x040031DD RID: 12765
		private static readonly IntPtr NativeMethodInfoPtr_get_ContainerID_Public_get_Int64_0;

		// Token: 0x040031DE RID: 12766
		private static readonly IntPtr NativeMethodInfoPtr_get_ParentField_Public_get_FieldInfo_0;

		// Token: 0x040031DF RID: 12767
		private static readonly IntPtr NativeMethodInfoPtr_get_ParentIndex_Public_get_Il2CppStructArray_1_Int32_0;
	}
}
