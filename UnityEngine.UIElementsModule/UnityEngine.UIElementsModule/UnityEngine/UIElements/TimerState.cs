using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000066 RID: 102
	[StructLayout(2)]
	public struct TimerState
	{
		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060004E7 RID: 1255 RVA: 0x00018720 File Offset: 0x00016920
		// (set) Token: 0x060004E8 RID: 1256 RVA: 0x00018764 File Offset: 0x00016964
		public unsafe long start
		{
			[CallerCount(88)]
			[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerState.NativeMethodInfoPtr_get_start_Public_get_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 492490, RefRangeEnd = 492497, XrefRangeStart = 492490, XrefRangeEnd = 492497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerState.NativeMethodInfoPtr_set_start_Public_set_Void_Int64_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x000187AC File Offset: 0x000169AC
		// (set) Token: 0x060004EA RID: 1258 RVA: 0x000187F0 File Offset: 0x000169F0
		public unsafe long now
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 71316, RefRangeEnd = 71318, XrefRangeStart = 71316, XrefRangeEnd = 71318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerState.NativeMethodInfoPtr_get_now_Public_get_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerState.NativeMethodInfoPtr_set_now_Public_set_Void_Int64_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060004EB RID: 1259 RVA: 0x00018838 File Offset: 0x00016A38
		public unsafe long deltaTime
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerState.NativeMethodInfoPtr_get_deltaTime_Public_get_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0001887C File Offset: 0x00016A7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624811, XrefRangeEnd = 624814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerState.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x000188D4 File Offset: 0x00016AD4
		[CallerCount(0)]
		public unsafe bool Equals(TimerState other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerState.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TimerState_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x00018928 File Offset: 0x00016B28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624814, XrefRangeEnd = 624817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerState.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x0001896C File Offset: 0x00016B6C
		// Note: this type is marked as 'beforefieldinit'.
		static TimerState()
		{
			Il2CppClassPointerStore<TimerState>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TimerState");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimerState>.NativeClassPtr);
			TimerState.NativeFieldInfoPtr_field_Private_Int64_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerState>.NativeClassPtr, "<start>k__BackingField");
			TimerState.NativeFieldInfoPtr_field_Private_Int64_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerState>.NativeClassPtr, "<now>k__BackingField");
			TimerState.NativeMethodInfoPtr_get_start_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerState>.NativeClassPtr, 100663858);
			TimerState.NativeMethodInfoPtr_set_start_Public_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerState>.NativeClassPtr, 100663859);
			TimerState.NativeMethodInfoPtr_get_now_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerState>.NativeClassPtr, 100663860);
			TimerState.NativeMethodInfoPtr_set_now_Public_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerState>.NativeClassPtr, 100663861);
			TimerState.NativeMethodInfoPtr_get_deltaTime_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerState>.NativeClassPtr, 100663862);
			TimerState.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerState>.NativeClassPtr, 100663863);
			TimerState.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TimerState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerState>.NativeClassPtr, 100663864);
			TimerState.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerState>.NativeClassPtr, 100663865);
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x00018A64 File Offset: 0x00016C64
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TimerState>.NativeClassPtr, ref this));
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x00018A78 File Offset: 0x00016C78
		public static bool operator ==(TimerState state1, TimerState state2)
		{
			return state1.Equals(state2);
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x00018A94 File Offset: 0x00016C94
		public static bool operator !=(TimerState state1, TimerState state2)
		{
			return !(state1 == state2);
		}

		// Token: 0x04000373 RID: 883
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int64_0;

		// Token: 0x04000374 RID: 884
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int64_1;

		// Token: 0x04000375 RID: 885
		private static readonly IntPtr NativeMethodInfoPtr_get_start_Public_get_Int64_0;

		// Token: 0x04000376 RID: 886
		private static readonly IntPtr NativeMethodInfoPtr_set_start_Public_set_Void_Int64_0;

		// Token: 0x04000377 RID: 887
		private static readonly IntPtr NativeMethodInfoPtr_get_now_Public_get_Int64_0;

		// Token: 0x04000378 RID: 888
		private static readonly IntPtr NativeMethodInfoPtr_set_now_Public_set_Void_Int64_0;

		// Token: 0x04000379 RID: 889
		private static readonly IntPtr NativeMethodInfoPtr_get_deltaTime_Public_get_Int64_0;

		// Token: 0x0400037A RID: 890
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x0400037B RID: 891
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TimerState_0;

		// Token: 0x0400037C RID: 892
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x0400037D RID: 893
		[FieldOffset(0)]
		public long field_Private_Int64_0;

		// Token: 0x0400037E RID: 894
		[FieldOffset(8)]
		public long field_Private_Int64_1;
	}
}
