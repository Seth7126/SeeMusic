using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Timeline
{
	// Token: 0x02000024 RID: 36
	[StructLayout(2)]
	public struct DiscreteTime
	{
		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x0000FAF8 File Offset: 0x0000DCF8
		public unsafe static double tickValue
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscreteTime.NativeMethodInfoPtr_get_tickValue_Public_Static_get_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000FB3C File Offset: 0x0000DD3C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 492490, RefRangeEnd = 492497, XrefRangeStart = 492490, XrefRangeEnd = 492497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DiscreteTime(long time)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscreteTime.NativeMethodInfoPtr__ctor_Private_Void_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000FB84 File Offset: 0x0000DD84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135388, XrefRangeEnd = 1135392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DiscreteTime(double time)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscreteTime.NativeMethodInfoPtr__ctor_Public_Void_Double_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000FBCC File Offset: 0x0000DDCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135392, XrefRangeEnd = 1135399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DiscreteTime(int time)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscreteTime.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000FC14 File Offset: 0x0000DE14
		[CallerCount(0)]
		public unsafe DiscreteTime OneTickBefore()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscreteTime.NativeMethodInfoPtr_OneTickBefore_Public_DiscreteTime_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000FC58 File Offset: 0x0000DE58
		[CallerCount(0)]
		public unsafe DiscreteTime OneTickAfter()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscreteTime.NativeMethodInfoPtr_OneTickAfter_Public_DiscreteTime_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000FC9C File Offset: 0x0000DE9C
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DiscreteTime FromTicks(long ticks)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ticks;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscreteTime.NativeMethodInfoPtr_FromTicks_Public_Static_DiscreteTime_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000FCF0 File Offset: 0x0000DEF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135399, XrefRangeEnd = 1135403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscreteTime.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0000FD48 File Offset: 0x0000DF48
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1135403, RefRangeEnd = 1135417, XrefRangeStart = 1135403, XrefRangeEnd = 1135403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(DiscreteTime other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscreteTime.NativeMethodInfoPtr_Equals_Public_Boolean_DiscreteTime_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000FD9C File Offset: 0x0000DF9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135417, XrefRangeEnd = 1135422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscreteTime.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0000FDF4 File Offset: 0x0000DFF4
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1135422, RefRangeEnd = 1135436, XrefRangeStart = 1135422, XrefRangeEnd = 1135422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long DoubleToDiscreteTime(double time)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscreteTime.NativeMethodInfoPtr_DoubleToDiscreteTime_Private_Static_Int64_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000FE48 File Offset: 0x0000E048
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135436, XrefRangeEnd = 1135440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long IntToDiscreteTime(int time)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscreteTime.NativeMethodInfoPtr_IntToDiscreteTime_Private_Static_Int64_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000FE9C File Offset: 0x0000E09C
		[CallerCount(0)]
		public unsafe static double ToDouble(long time)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscreteTime.NativeMethodInfoPtr_ToDouble_Private_Static_Double_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0000FEF0 File Offset: 0x0000E0F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1135443, RefRangeEnd = 1135445, XrefRangeStart = 1135440, XrefRangeEnd = 1135443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator double(DiscreteTime b)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscreteTime.NativeMethodInfoPtr_op_Explicit_Public_Static_Double_DiscreteTime_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0000FF44 File Offset: 0x0000E144
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1135449, RefRangeEnd = 1135452, XrefRangeStart = 1135445, XrefRangeEnd = 1135449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator DiscreteTime(double time)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscreteTime.NativeMethodInfoPtr_op_Explicit_Public_Static_DiscreteTime_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0000FF98 File Offset: 0x0000E198
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1135459, RefRangeEnd = 1135461, XrefRangeStart = 1135452, XrefRangeEnd = 1135459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator DiscreteTime(int time)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscreteTime.NativeMethodInfoPtr_op_Implicit_Public_Static_DiscreteTime_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0000FFEC File Offset: 0x0000E1EC
		[CallerCount(1835)]
		[CachedScanResults(RefRangeStart = 506673, RefRangeEnd = 508508, XrefRangeStart = 506673, XrefRangeEnd = 508508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(DiscreteTime lhs, DiscreteTime rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscreteTime.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_DiscreteTime_DiscreteTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x00010054 File Offset: 0x0000E254
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1135464, RefRangeEnd = 1135465, XrefRangeStart = 1135461, XrefRangeEnd = 1135464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(DiscreteTime lhs, DiscreteTime rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscreteTime.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_DiscreteTime_DiscreteTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x000100BC File Offset: 0x0000E2BC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1135465, RefRangeEnd = 1135468, XrefRangeStart = 1135465, XrefRangeEnd = 1135465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator <=(DiscreteTime lhs, DiscreteTime rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscreteTime.NativeMethodInfoPtr_op_LessThanOrEqual_Public_Static_Boolean_DiscreteTime_DiscreteTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00010124 File Offset: 0x0000E324
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1135468, RefRangeEnd = 1135469, XrefRangeStart = 1135468, XrefRangeEnd = 1135468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator >=(DiscreteTime lhs, DiscreteTime rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscreteTime.NativeMethodInfoPtr_op_GreaterThanOrEqual_Public_Static_Boolean_DiscreteTime_DiscreteTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0001018C File Offset: 0x0000E38C
		[CallerCount(0)]
		public unsafe static DiscreteTime operator -(DiscreteTime lhs, DiscreteTime rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscreteTime.NativeMethodInfoPtr_op_Subtraction_Public_Static_DiscreteTime_DiscreteTime_DiscreteTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x000101F4 File Offset: 0x0000E3F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135469, XrefRangeEnd = 1135470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscreteTime.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00010230 File Offset: 0x0000E430
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135470, XrefRangeEnd = 1135471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscreteTime.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00010274 File Offset: 0x0000E474
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1135475, RefRangeEnd = 1135476, XrefRangeStart = 1135471, XrefRangeEnd = 1135475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DiscreteTime Max(DiscreteTime lhs, DiscreteTime rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscreteTime.NativeMethodInfoPtr_Max_Public_Static_DiscreteTime_DiscreteTime_DiscreteTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002CC RID: 716 RVA: 0x000102DC File Offset: 0x0000E4DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135476, XrefRangeEnd = 1135480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long GetNearestTick(double time)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscreteTime.NativeMethodInfoPtr_GetNearestTick_Public_Static_Int64_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00010330 File Offset: 0x0000E530
		// Note: this type is marked as 'beforefieldinit'.
		static DiscreteTime()
		{
			Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "DiscreteTime");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr);
			DiscreteTime.NativeFieldInfoPtr_k_Tick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr, "k_Tick");
			DiscreteTime.NativeFieldInfoPtr_kMaxTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr, "kMaxTime");
			DiscreteTime.NativeFieldInfoPtr_m_DiscreteTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr, "m_DiscreteTime");
			DiscreteTime.NativeMethodInfoPtr_get_tickValue_Public_Static_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr, 100663681);
			DiscreteTime.NativeMethodInfoPtr__ctor_Private_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr, 100663682);
			DiscreteTime.NativeMethodInfoPtr__ctor_Public_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr, 100663683);
			DiscreteTime.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr, 100663684);
			DiscreteTime.NativeMethodInfoPtr_OneTickBefore_Public_DiscreteTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr, 100663685);
			DiscreteTime.NativeMethodInfoPtr_OneTickAfter_Public_DiscreteTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr, 100663686);
			DiscreteTime.NativeMethodInfoPtr_FromTicks_Public_Static_DiscreteTime_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr, 100663687);
			DiscreteTime.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr, 100663688);
			DiscreteTime.NativeMethodInfoPtr_Equals_Public_Boolean_DiscreteTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr, 100663689);
			DiscreteTime.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr, 100663690);
			DiscreteTime.NativeMethodInfoPtr_DoubleToDiscreteTime_Private_Static_Int64_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr, 100663691);
			DiscreteTime.NativeMethodInfoPtr_IntToDiscreteTime_Private_Static_Int64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr, 100663692);
			DiscreteTime.NativeMethodInfoPtr_ToDouble_Private_Static_Double_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr, 100663693);
			DiscreteTime.NativeMethodInfoPtr_op_Explicit_Public_Static_Double_DiscreteTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr, 100663694);
			DiscreteTime.NativeMethodInfoPtr_op_Explicit_Public_Static_DiscreteTime_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr, 100663695);
			DiscreteTime.NativeMethodInfoPtr_op_Implicit_Public_Static_DiscreteTime_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr, 100663696);
			DiscreteTime.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_DiscreteTime_DiscreteTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr, 100663697);
			DiscreteTime.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_DiscreteTime_DiscreteTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr, 100663698);
			DiscreteTime.NativeMethodInfoPtr_op_LessThanOrEqual_Public_Static_Boolean_DiscreteTime_DiscreteTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr, 100663699);
			DiscreteTime.NativeMethodInfoPtr_op_GreaterThanOrEqual_Public_Static_Boolean_DiscreteTime_DiscreteTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr, 100663700);
			DiscreteTime.NativeMethodInfoPtr_op_Subtraction_Public_Static_DiscreteTime_DiscreteTime_DiscreteTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr, 100663701);
			DiscreteTime.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr, 100663702);
			DiscreteTime.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr, 100663703);
			DiscreteTime.NativeMethodInfoPtr_Max_Public_Static_DiscreteTime_DiscreteTime_DiscreteTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr, 100663704);
			DiscreteTime.NativeMethodInfoPtr_GetNearestTick_Public_Static_Int64_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr, 100663705);
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00010590 File Offset: 0x0000E790
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DiscreteTime>.NativeClassPtr, ref this));
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060002CF RID: 719 RVA: 0x000105A4 File Offset: 0x0000E7A4
		// (set) Token: 0x060002D0 RID: 720 RVA: 0x000105C2 File Offset: 0x0000E7C2
		public unsafe static double k_Tick
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(DiscreteTime.NativeFieldInfoPtr_k_Tick, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DiscreteTime.NativeFieldInfoPtr_k_Tick, (void*)(&value));
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x000105D4 File Offset: 0x0000E7D4
		// (set) Token: 0x060002D2 RID: 722 RVA: 0x000105F2 File Offset: 0x0000E7F2
		public unsafe static DiscreteTime kMaxTime
		{
			get
			{
				DiscreteTime discreteTime;
				IL2CPP.il2cpp_field_static_get_value(DiscreteTime.NativeFieldInfoPtr_kMaxTime, (void*)(&discreteTime));
				return discreteTime;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DiscreteTime.NativeFieldInfoPtr_kMaxTime, (void*)(&value));
			}
		}

		// Token: 0x04000236 RID: 566
		private static readonly IntPtr NativeFieldInfoPtr_k_Tick;

		// Token: 0x04000237 RID: 567
		private static readonly IntPtr NativeFieldInfoPtr_kMaxTime;

		// Token: 0x04000238 RID: 568
		private static readonly IntPtr NativeFieldInfoPtr_m_DiscreteTime;

		// Token: 0x04000239 RID: 569
		private static readonly IntPtr NativeMethodInfoPtr_get_tickValue_Public_Static_get_Double_0;

		// Token: 0x0400023A RID: 570
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Int64_0;

		// Token: 0x0400023B RID: 571
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Double_0;

		// Token: 0x0400023C RID: 572
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x0400023D RID: 573
		private static readonly IntPtr NativeMethodInfoPtr_OneTickBefore_Public_DiscreteTime_0;

		// Token: 0x0400023E RID: 574
		private static readonly IntPtr NativeMethodInfoPtr_OneTickAfter_Public_DiscreteTime_0;

		// Token: 0x0400023F RID: 575
		private static readonly IntPtr NativeMethodInfoPtr_FromTicks_Public_Static_DiscreteTime_Int64_0;

		// Token: 0x04000240 RID: 576
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0;

		// Token: 0x04000241 RID: 577
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Boolean_DiscreteTime_0;

		// Token: 0x04000242 RID: 578
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000243 RID: 579
		private static readonly IntPtr NativeMethodInfoPtr_DoubleToDiscreteTime_Private_Static_Int64_Double_0;

		// Token: 0x04000244 RID: 580
		private static readonly IntPtr NativeMethodInfoPtr_IntToDiscreteTime_Private_Static_Int64_Int32_0;

		// Token: 0x04000245 RID: 581
		private static readonly IntPtr NativeMethodInfoPtr_ToDouble_Private_Static_Double_Int64_0;

		// Token: 0x04000246 RID: 582
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Double_DiscreteTime_0;

		// Token: 0x04000247 RID: 583
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_DiscreteTime_Double_0;

		// Token: 0x04000248 RID: 584
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_DiscreteTime_Int32_0;

		// Token: 0x04000249 RID: 585
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_DiscreteTime_DiscreteTime_0;

		// Token: 0x0400024A RID: 586
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_DiscreteTime_DiscreteTime_0;

		// Token: 0x0400024B RID: 587
		private static readonly IntPtr NativeMethodInfoPtr_op_LessThanOrEqual_Public_Static_Boolean_DiscreteTime_DiscreteTime_0;

		// Token: 0x0400024C RID: 588
		private static readonly IntPtr NativeMethodInfoPtr_op_GreaterThanOrEqual_Public_Static_Boolean_DiscreteTime_DiscreteTime_0;

		// Token: 0x0400024D RID: 589
		private static readonly IntPtr NativeMethodInfoPtr_op_Subtraction_Public_Static_DiscreteTime_DiscreteTime_DiscreteTime_0;

		// Token: 0x0400024E RID: 590
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0400024F RID: 591
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000250 RID: 592
		private static readonly IntPtr NativeMethodInfoPtr_Max_Public_Static_DiscreteTime_DiscreteTime_DiscreteTime_0;

		// Token: 0x04000251 RID: 593
		private static readonly IntPtr NativeMethodInfoPtr_GetNearestTick_Public_Static_Int64_Double_0;

		// Token: 0x04000252 RID: 594
		[FieldOffset(0)]
		public readonly long m_DiscreteTime;
	}
}
