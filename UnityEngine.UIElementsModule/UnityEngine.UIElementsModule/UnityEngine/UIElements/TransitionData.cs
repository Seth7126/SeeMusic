using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000296 RID: 662
	public sealed class TransitionData : ValueType
	{
		// Token: 0x060023EC RID: 9196 RVA: 0x000AA6C4 File Offset: 0x000A88C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661582, XrefRangeEnd = 661608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TransitionData Copy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransitionData.NativeMethodInfoPtr_Copy_Public_Virtual_Final_New_TransitionData_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new TransitionData(intPtr);
		}

		// Token: 0x060023ED RID: 9197 RVA: 0x000AA714 File Offset: 0x000A8914
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661608, XrefRangeEnd = 661623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyFrom(ref TransitionData other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransitionData.NativeMethodInfoPtr_CopyFrom_Public_Virtual_Final_New_Void_byref_TransitionData_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060023EE RID: 9198 RVA: 0x000AA774 File Offset: 0x000A8974
		[CallerCount(0)]
		public unsafe static bool operator ==(TransitionData lhs, TransitionData rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(lhs));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(rhs));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransitionData.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_TransitionData_TransitionData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060023EF RID: 9199 RVA: 0x000AA7F0 File Offset: 0x000A89F0
		[CallerCount(0)]
		public unsafe bool Equals(TransitionData other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransitionData.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TransitionData_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060023F0 RID: 9200 RVA: 0x000AA864 File Offset: 0x000A8A64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661623, XrefRangeEnd = 661626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransitionData.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060023F1 RID: 9201 RVA: 0x000AA8D0 File Offset: 0x000A8AD0
		[CallerCount(0)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransitionData.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060023F2 RID: 9202 RVA: 0x000AA928 File Offset: 0x000A8B28
		// Note: this type is marked as 'beforefieldinit'.
		static TransitionData()
		{
			Il2CppClassPointerStore<TransitionData>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TransitionData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TransitionData>.NativeClassPtr);
			TransitionData.NativeFieldInfoPtr_transitionDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TransitionData>.NativeClassPtr, "transitionDelay");
			TransitionData.NativeFieldInfoPtr_transitionDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TransitionData>.NativeClassPtr, "transitionDuration");
			TransitionData.NativeFieldInfoPtr_transitionProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TransitionData>.NativeClassPtr, "transitionProperty");
			TransitionData.NativeFieldInfoPtr_transitionTimingFunction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TransitionData>.NativeClassPtr, "transitionTimingFunction");
			TransitionData.NativeMethodInfoPtr_Copy_Public_Virtual_Final_New_TransitionData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransitionData>.NativeClassPtr, 100667562);
			TransitionData.NativeMethodInfoPtr_CopyFrom_Public_Virtual_Final_New_Void_byref_TransitionData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransitionData>.NativeClassPtr, 100667563);
			TransitionData.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_TransitionData_TransitionData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransitionData>.NativeClassPtr, 100667564);
			TransitionData.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TransitionData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransitionData>.NativeClassPtr, 100667565);
			TransitionData.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransitionData>.NativeClassPtr, 100667566);
			TransitionData.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransitionData>.NativeClassPtr, 100667567);
		}

		// Token: 0x060023F3 RID: 9203 RVA: 0x0000679C File Offset: 0x0000499C
		public TransitionData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060023F4 RID: 9204 RVA: 0x000AAA20 File Offset: 0x000A8C20
		public TransitionData()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TransitionData>.NativeClassPtr))
		{
		}

		// Token: 0x17000B23 RID: 2851
		// (get) Token: 0x060023F5 RID: 9205 RVA: 0x000AAA34 File Offset: 0x000A8C34
		// (set) Token: 0x060023F6 RID: 9206 RVA: 0x000AAA68 File Offset: 0x000A8C68
		public unsafe List<TimeValue> transitionDelay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TransitionData.NativeFieldInfoPtr_transitionDelay);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TimeValue>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TransitionData.NativeFieldInfoPtr_transitionDelay), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B24 RID: 2852
		// (get) Token: 0x060023F7 RID: 9207 RVA: 0x000AAA90 File Offset: 0x000A8C90
		// (set) Token: 0x060023F8 RID: 9208 RVA: 0x000AAAC4 File Offset: 0x000A8CC4
		public unsafe List<TimeValue> transitionDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TransitionData.NativeFieldInfoPtr_transitionDuration);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TimeValue>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TransitionData.NativeFieldInfoPtr_transitionDuration), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B25 RID: 2853
		// (get) Token: 0x060023F9 RID: 9209 RVA: 0x000AAAEC File Offset: 0x000A8CEC
		// (set) Token: 0x060023FA RID: 9210 RVA: 0x000AAB20 File Offset: 0x000A8D20
		public unsafe List<StylePropertyName> transitionProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TransitionData.NativeFieldInfoPtr_transitionProperty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<StylePropertyName>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TransitionData.NativeFieldInfoPtr_transitionProperty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B26 RID: 2854
		// (get) Token: 0x060023FB RID: 9211 RVA: 0x000AAB48 File Offset: 0x000A8D48
		// (set) Token: 0x060023FC RID: 9212 RVA: 0x000AAB7C File Offset: 0x000A8D7C
		public unsafe List<EasingFunction> transitionTimingFunction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TransitionData.NativeFieldInfoPtr_transitionTimingFunction);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<EasingFunction>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TransitionData.NativeFieldInfoPtr_transitionTimingFunction), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060023FD RID: 9213 RVA: 0x000AABA4 File Offset: 0x000A8DA4
		public static bool operator !=(TransitionData lhs, TransitionData rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x0400194B RID: 6475
		private static readonly IntPtr NativeFieldInfoPtr_transitionDelay;

		// Token: 0x0400194C RID: 6476
		private static readonly IntPtr NativeFieldInfoPtr_transitionDuration;

		// Token: 0x0400194D RID: 6477
		private static readonly IntPtr NativeFieldInfoPtr_transitionProperty;

		// Token: 0x0400194E RID: 6478
		private static readonly IntPtr NativeFieldInfoPtr_transitionTimingFunction;

		// Token: 0x0400194F RID: 6479
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Public_Virtual_Final_New_TransitionData_0;

		// Token: 0x04001950 RID: 6480
		private static readonly IntPtr NativeMethodInfoPtr_CopyFrom_Public_Virtual_Final_New_Void_byref_TransitionData_0;

		// Token: 0x04001951 RID: 6481
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_TransitionData_TransitionData_0;

		// Token: 0x04001952 RID: 6482
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TransitionData_0;

		// Token: 0x04001953 RID: 6483
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001954 RID: 6484
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
	}
}
