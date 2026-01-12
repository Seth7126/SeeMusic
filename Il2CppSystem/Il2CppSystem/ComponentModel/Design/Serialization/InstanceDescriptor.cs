using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.ComponentModel.Design.Serialization
{
	// Token: 0x0200030B RID: 779
	public sealed class InstanceDescriptor : Object
	{
		// Token: 0x06002CB8 RID: 11448 RVA: 0x000E0954 File Offset: 0x000DEB54
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 615411, RefRangeEnd = 615419, XrefRangeStart = 615410, XrefRangeEnd = 615411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InstanceDescriptor(MemberInfo member, ICollection arguments)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InstanceDescriptor>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstanceDescriptor.NativeMethodInfoPtr__ctor_Public_Void_MemberInfo_ICollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CB9 RID: 11449 RVA: 0x000E09D0 File Offset: 0x000DEBD0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 615459, RefRangeEnd = 615460, XrefRangeStart = 615419, XrefRangeEnd = 615459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InstanceDescriptor(MemberInfo member, ICollection arguments, bool isComplete)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InstanceDescriptor>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isComplete;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstanceDescriptor.NativeMethodInfoPtr__ctor_Public_Void_MemberInfo_ICollection_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000DC7 RID: 3527
		// (get) Token: 0x06002CBA RID: 11450 RVA: 0x000E0A60 File Offset: 0x000DEC60
		public unsafe ICollection Arguments
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstanceDescriptor.NativeMethodInfoPtr_get_Arguments_Public_get_ICollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection>(intPtr3) : null;
			}
		}

		// Token: 0x17000DC8 RID: 3528
		// (get) Token: 0x06002CBB RID: 11451 RVA: 0x000E0AB8 File Offset: 0x000DECB8
		public unsafe MemberInfo MemberInfo
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstanceDescriptor.NativeMethodInfoPtr_get_MemberInfo_Public_get_MemberInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MemberInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06002CBC RID: 11452 RVA: 0x000E0B10 File Offset: 0x000DED10
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 615486, RefRangeEnd = 615488, XrefRangeStart = 615460, XrefRangeEnd = 615486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Invoke()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstanceDescriptor.NativeMethodInfoPtr_Invoke_Public_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002CBD RID: 11453 RVA: 0x000E0B68 File Offset: 0x000DED68
		// Note: this type is marked as 'beforefieldinit'.
		static InstanceDescriptor()
		{
			Il2CppClassPointerStore<InstanceDescriptor>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel.Design.Serialization", "InstanceDescriptor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InstanceDescriptor>.NativeClassPtr);
			InstanceDescriptor.NativeFieldInfoPtr_field_Private_ICollection_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstanceDescriptor>.NativeClassPtr, "<Arguments>k__BackingField");
			InstanceDescriptor.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstanceDescriptor>.NativeClassPtr, "<IsComplete>k__BackingField");
			InstanceDescriptor.NativeFieldInfoPtr_field_Private_MemberInfo_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstanceDescriptor>.NativeClassPtr, "<MemberInfo>k__BackingField");
			InstanceDescriptor.NativeMethodInfoPtr__ctor_Public_Void_MemberInfo_ICollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstanceDescriptor>.NativeClassPtr, 100668687);
			InstanceDescriptor.NativeMethodInfoPtr__ctor_Public_Void_MemberInfo_ICollection_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstanceDescriptor>.NativeClassPtr, 100668688);
			InstanceDescriptor.NativeMethodInfoPtr_get_Arguments_Public_get_ICollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstanceDescriptor>.NativeClassPtr, 100668689);
			InstanceDescriptor.NativeMethodInfoPtr_get_MemberInfo_Public_get_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstanceDescriptor>.NativeClassPtr, 100668690);
			InstanceDescriptor.NativeMethodInfoPtr_Invoke_Public_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstanceDescriptor>.NativeClassPtr, 100668691);
		}

		// Token: 0x06002CBE RID: 11454 RVA: 0x0000257C File Offset: 0x0000077C
		public InstanceDescriptor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000DC4 RID: 3524
		// (get) Token: 0x06002CBF RID: 11455 RVA: 0x000E0C38 File Offset: 0x000DEE38
		// (set) Token: 0x06002CC0 RID: 11456 RVA: 0x000E0C6C File Offset: 0x000DEE6C
		public unsafe ICollection field_Private_ICollection_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstanceDescriptor.NativeFieldInfoPtr_field_Private_ICollection_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstanceDescriptor.NativeFieldInfoPtr_field_Private_ICollection_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DC5 RID: 3525
		// (get) Token: 0x06002CC1 RID: 11457 RVA: 0x000E0C94 File Offset: 0x000DEE94
		// (set) Token: 0x06002CC2 RID: 11458 RVA: 0x000E0CBC File Offset: 0x000DEEBC
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstanceDescriptor.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstanceDescriptor.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000DC6 RID: 3526
		// (get) Token: 0x06002CC3 RID: 11459 RVA: 0x000E0CE0 File Offset: 0x000DEEE0
		// (set) Token: 0x06002CC4 RID: 11460 RVA: 0x000E0D14 File Offset: 0x000DEF14
		public unsafe MemberInfo field_Private_MemberInfo_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstanceDescriptor.NativeFieldInfoPtr_field_Private_MemberInfo_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemberInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstanceDescriptor.NativeFieldInfoPtr_field_Private_MemberInfo_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040022E6 RID: 8934
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ICollection_0;

		// Token: 0x040022E7 RID: 8935
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x040022E8 RID: 8936
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MemberInfo_0;

		// Token: 0x040022E9 RID: 8937
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MemberInfo_ICollection_0;

		// Token: 0x040022EA RID: 8938
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MemberInfo_ICollection_Boolean_0;

		// Token: 0x040022EB RID: 8939
		private static readonly IntPtr NativeMethodInfoPtr_get_Arguments_Public_get_ICollection_0;

		// Token: 0x040022EC RID: 8940
		private static readonly IntPtr NativeMethodInfoPtr_get_MemberInfo_Public_get_MemberInfo_0;

		// Token: 0x040022ED RID: 8941
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Object_0;
	}
}
