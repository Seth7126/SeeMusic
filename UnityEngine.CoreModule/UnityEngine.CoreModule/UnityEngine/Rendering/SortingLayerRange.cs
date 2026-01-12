using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020008FE RID: 2302
	[StructLayout(2)]
	public struct SortingLayerRange
	{
		// Token: 0x06003058 RID: 12376 RVA: 0x0009C948 File Offset: 0x0009AB48
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 572308, RefRangeEnd = 572314, XrefRangeStart = 572308, XrefRangeEnd = 572314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SortingLayerRange(short lowerBound, short upperBound)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lowerBound;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperBound;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortingLayerRange.NativeMethodInfoPtr__ctor_Public_Void_Int16_Int16_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x06003059 RID: 12377 RVA: 0x0009C9A0 File Offset: 0x0009ABA0
		// (set) Token: 0x06003061 RID: 12385 RVA: 0x0009CC52 File Offset: 0x0009AE52
		public unsafe short lowerBound
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 844731, RefRangeEnd = 844734, XrefRangeStart = 844731, XrefRangeEnd = 844731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortingLayerRange.NativeMethodInfoPtr_get_lowerBound_Public_get_Int16_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_LowerBound = value;
			}
		}

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x0600305A RID: 12378 RVA: 0x0009C9E4 File Offset: 0x0009ABE4
		// (set) Token: 0x06003062 RID: 12386 RVA: 0x0009CC5C File Offset: 0x0009AE5C
		public unsafe short upperBound
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 844734, RefRangeEnd = 844738, XrefRangeStart = 844734, XrefRangeEnd = 844734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortingLayerRange.NativeMethodInfoPtr_get_upperBound_Public_get_Int16_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_UpperBound = value;
			}
		}

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x0600305B RID: 12379 RVA: 0x0009CA28 File Offset: 0x0009AC28
		public unsafe static SortingLayerRange all
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 844738, RefRangeEnd = 844740, XrefRangeStart = 844738, XrefRangeEnd = 844738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortingLayerRange.NativeMethodInfoPtr_get_all_Public_Static_get_SortingLayerRange_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600305C RID: 12380 RVA: 0x0009CA6C File Offset: 0x0009AC6C
		[CallerCount(0)]
		public unsafe bool Equals(SortingLayerRange other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortingLayerRange.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_SortingLayerRange_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600305D RID: 12381 RVA: 0x0009CAC0 File Offset: 0x0009ACC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844740, XrefRangeEnd = 844743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortingLayerRange.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600305E RID: 12382 RVA: 0x0009CB18 File Offset: 0x0009AD18
		[CallerCount(0)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortingLayerRange.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600305F RID: 12383 RVA: 0x0009CB5C File Offset: 0x0009AD5C
		// Note: this type is marked as 'beforefieldinit'.
		static SortingLayerRange()
		{
			Il2CppClassPointerStore<SortingLayerRange>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "SortingLayerRange");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SortingLayerRange>.NativeClassPtr);
			SortingLayerRange.NativeFieldInfoPtr_m_LowerBound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortingLayerRange>.NativeClassPtr, "m_LowerBound");
			SortingLayerRange.NativeFieldInfoPtr_m_UpperBound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortingLayerRange>.NativeClassPtr, "m_UpperBound");
			SortingLayerRange.NativeMethodInfoPtr__ctor_Public_Void_Int16_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortingLayerRange>.NativeClassPtr, 100666873);
			SortingLayerRange.NativeMethodInfoPtr_get_lowerBound_Public_get_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortingLayerRange>.NativeClassPtr, 100666874);
			SortingLayerRange.NativeMethodInfoPtr_get_upperBound_Public_get_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortingLayerRange>.NativeClassPtr, 100666875);
			SortingLayerRange.NativeMethodInfoPtr_get_all_Public_Static_get_SortingLayerRange_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortingLayerRange>.NativeClassPtr, 100666876);
			SortingLayerRange.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_SortingLayerRange_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortingLayerRange>.NativeClassPtr, 100666877);
			SortingLayerRange.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortingLayerRange>.NativeClassPtr, 100666878);
			SortingLayerRange.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortingLayerRange>.NativeClassPtr, 100666879);
		}

		// Token: 0x06003060 RID: 12384 RVA: 0x0009CC40 File Offset: 0x0009AE40
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SortingLayerRange>.NativeClassPtr, ref this));
		}

		// Token: 0x06003063 RID: 12387 RVA: 0x0009CC68 File Offset: 0x0009AE68
		public static bool operator !=(SortingLayerRange lhs, SortingLayerRange rhs)
		{
			return !lhs.Equals(rhs);
		}

		// Token: 0x06003064 RID: 12388 RVA: 0x0009CC88 File Offset: 0x0009AE88
		public static bool operator ==(SortingLayerRange lhs, SortingLayerRange rhs)
		{
			return lhs.Equals(rhs);
		}

		// Token: 0x04001E85 RID: 7813
		private static readonly IntPtr NativeFieldInfoPtr_m_LowerBound;

		// Token: 0x04001E86 RID: 7814
		private static readonly IntPtr NativeFieldInfoPtr_m_UpperBound;

		// Token: 0x04001E87 RID: 7815
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int16_Int16_0;

		// Token: 0x04001E88 RID: 7816
		private static readonly IntPtr NativeMethodInfoPtr_get_lowerBound_Public_get_Int16_0;

		// Token: 0x04001E89 RID: 7817
		private static readonly IntPtr NativeMethodInfoPtr_get_upperBound_Public_get_Int16_0;

		// Token: 0x04001E8A RID: 7818
		private static readonly IntPtr NativeMethodInfoPtr_get_all_Public_Static_get_SortingLayerRange_0;

		// Token: 0x04001E8B RID: 7819
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_SortingLayerRange_0;

		// Token: 0x04001E8C RID: 7820
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001E8D RID: 7821
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001E8E RID: 7822
		[FieldOffset(0)]
		public short m_LowerBound;

		// Token: 0x04001E8F RID: 7823
		[FieldOffset(2)]
		public short m_UpperBound;
	}
}
