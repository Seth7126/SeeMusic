using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;

namespace Il2CppSystem.Dynamic
{
	// Token: 0x0200032C RID: 812
	public sealed class CallInfo : Object
	{
		// Token: 0x06001A52 RID: 6738 RVA: 0x000937F0 File Offset: 0x000919F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 873090, RefRangeEnd = 873091, XrefRangeStart = 873061, XrefRangeEnd = 873090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CallInfo(int argCount, IEnumerable<string> argNames)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CallInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref argCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argNames);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallInfo.NativeMethodInfoPtr__ctor_Public_Void_Int32_IEnumerable_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06001A53 RID: 6739 RVA: 0x00093868 File Offset: 0x00091A68
		public unsafe int ArgumentCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallInfo.NativeMethodInfoPtr_get_ArgumentCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06001A54 RID: 6740 RVA: 0x000938B8 File Offset: 0x00091AB8
		public unsafe ReadOnlyCollection<string> ArgumentNames
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallInfo.NativeMethodInfoPtr_get_ArgumentNames_Public_get_ReadOnlyCollection_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<string>>(intPtr3) : null;
			}
		}

		// Token: 0x06001A55 RID: 6741 RVA: 0x00093910 File Offset: 0x00091B10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873091, XrefRangeEnd = 873094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallInfo.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001A56 RID: 6742 RVA: 0x00093960 File Offset: 0x00091B60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873094, XrefRangeEnd = 873099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallInfo.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A57 RID: 6743 RVA: 0x000939C8 File Offset: 0x00091BC8
		// Note: this type is marked as 'beforefieldinit'.
		static CallInfo()
		{
			Il2CppClassPointerStore<CallInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Dynamic", "CallInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CallInfo>.NativeClassPtr);
			CallInfo.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CallInfo>.NativeClassPtr, "<ArgumentCount>k__BackingField");
			CallInfo.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CallInfo>.NativeClassPtr, "<ArgumentNames>k__BackingField");
			CallInfo.NativeMethodInfoPtr__ctor_Public_Void_Int32_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallInfo>.NativeClassPtr, 100666521);
			CallInfo.NativeMethodInfoPtr_get_ArgumentCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallInfo>.NativeClassPtr, 100666522);
			CallInfo.NativeMethodInfoPtr_get_ArgumentNames_Public_get_ReadOnlyCollection_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallInfo>.NativeClassPtr, 100666523);
			CallInfo.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallInfo>.NativeClassPtr, 100666524);
			CallInfo.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallInfo>.NativeClassPtr, 100666525);
		}

		// Token: 0x06001A58 RID: 6744 RVA: 0x00002075 File Offset: 0x00000275
		public CallInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06001A59 RID: 6745 RVA: 0x00093A84 File Offset: 0x00091C84
		// (set) Token: 0x06001A5A RID: 6746 RVA: 0x00093AAC File Offset: 0x00091CAC
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CallInfo.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CallInfo.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06001A5B RID: 6747 RVA: 0x00093AD0 File Offset: 0x00091CD0
		// (set) Token: 0x06001A5C RID: 6748 RVA: 0x00093B04 File Offset: 0x00091D04
		public unsafe ReadOnlyCollection<string> field_Private_ReadOnlyCollection_1_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CallInfo.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_String_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CallInfo.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_String_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040011B3 RID: 4531
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x040011B4 RID: 4532
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_String_0;

		// Token: 0x040011B5 RID: 4533
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_IEnumerable_1_String_0;

		// Token: 0x040011B6 RID: 4534
		private static readonly IntPtr NativeMethodInfoPtr_get_ArgumentCount_Public_get_Int32_0;

		// Token: 0x040011B7 RID: 4535
		private static readonly IntPtr NativeMethodInfoPtr_get_ArgumentNames_Public_get_ReadOnlyCollection_1_String_0;

		// Token: 0x040011B8 RID: 4536
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040011B9 RID: 4537
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;
	}
}
