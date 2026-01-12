using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200015B RID: 347
	public class SelectorActiveAxis : ActiveAxis
	{
		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x06001B79 RID: 7033 RVA: 0x0009833C File Offset: 0x0009653C
		public unsafe int lastDepth
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 523343, XrefRangeEnd = 523344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SelectorActiveAxis.NativeMethodInfoPtr_get_lastDepth_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001B7A RID: 7034 RVA: 0x0009838C File Offset: 0x0009658C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 523344, XrefRangeEnd = 523352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SelectorActiveAxis(Asttree axisTree, ConstraintStruct cs)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SelectorActiveAxis>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(axisTree);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SelectorActiveAxis.NativeMethodInfoPtr__ctor_Public_Void_Asttree_ConstraintStruct_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B7B RID: 7035 RVA: 0x00098408 File Offset: 0x00096608
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 523352, XrefRangeEnd = 523359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool EndElement(string localname, string param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(localname);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SelectorActiveAxis.NativeMethodInfoPtr_EndElement_Public_Virtual_Boolean_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001B7C RID: 7036 RVA: 0x00098494 File Offset: 0x00096694
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 523384, RefRangeEnd = 523386, XrefRangeStart = 523359, XrefRangeEnd = 523384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int PushKS(int errline, int errcol)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref errline;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref errcol;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SelectorActiveAxis.NativeMethodInfoPtr_PushKS_Public_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001B7D RID: 7037 RVA: 0x0009850C File Offset: 0x0009670C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 523388, RefRangeEnd = 523390, XrefRangeStart = 523386, XrefRangeEnd = 523388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KeySequence PopKS()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SelectorActiveAxis.NativeMethodInfoPtr_PopKS_Public_KeySequence_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<KeySequence>(intPtr3) : null;
		}

		// Token: 0x06001B7E RID: 7038 RVA: 0x00098564 File Offset: 0x00096764
		// Note: this type is marked as 'beforefieldinit'.
		static SelectorActiveAxis()
		{
			Il2CppClassPointerStore<SelectorActiveAxis>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "SelectorActiveAxis");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SelectorActiveAxis>.NativeClassPtr);
			SelectorActiveAxis.NativeFieldInfoPtr_cs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SelectorActiveAxis>.NativeClassPtr, "cs");
			SelectorActiveAxis.NativeFieldInfoPtr_KSs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SelectorActiveAxis>.NativeClassPtr, "KSs");
			SelectorActiveAxis.NativeFieldInfoPtr_KSpointer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SelectorActiveAxis>.NativeClassPtr, "KSpointer");
			SelectorActiveAxis.NativeMethodInfoPtr_get_lastDepth_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SelectorActiveAxis>.NativeClassPtr, 100667129);
			SelectorActiveAxis.NativeMethodInfoPtr__ctor_Public_Void_Asttree_ConstraintStruct_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SelectorActiveAxis>.NativeClassPtr, 100667130);
			SelectorActiveAxis.NativeMethodInfoPtr_EndElement_Public_Virtual_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SelectorActiveAxis>.NativeClassPtr, 100667131);
			SelectorActiveAxis.NativeMethodInfoPtr_PushKS_Public_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SelectorActiveAxis>.NativeClassPtr, 100667132);
			SelectorActiveAxis.NativeMethodInfoPtr_PopKS_Public_KeySequence_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SelectorActiveAxis>.NativeClassPtr, 100667133);
		}

		// Token: 0x06001B7F RID: 7039 RVA: 0x0009823C File Offset: 0x0009643C
		public SelectorActiveAxis(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x06001B80 RID: 7040 RVA: 0x00098634 File Offset: 0x00096834
		// (set) Token: 0x06001B81 RID: 7041 RVA: 0x00098668 File Offset: 0x00096868
		public unsafe ConstraintStruct cs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SelectorActiveAxis.NativeFieldInfoPtr_cs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConstraintStruct>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SelectorActiveAxis.NativeFieldInfoPtr_cs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x06001B82 RID: 7042 RVA: 0x00098690 File Offset: 0x00096890
		// (set) Token: 0x06001B83 RID: 7043 RVA: 0x000986C4 File Offset: 0x000968C4
		public unsafe ArrayList KSs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SelectorActiveAxis.NativeFieldInfoPtr_KSs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SelectorActiveAxis.NativeFieldInfoPtr_KSs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x06001B84 RID: 7044 RVA: 0x000986EC File Offset: 0x000968EC
		// (set) Token: 0x06001B85 RID: 7045 RVA: 0x00098714 File Offset: 0x00096914
		public unsafe int KSpointer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SelectorActiveAxis.NativeFieldInfoPtr_KSpointer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SelectorActiveAxis.NativeFieldInfoPtr_KSpointer)) = value;
			}
		}

		// Token: 0x04001631 RID: 5681
		private static readonly IntPtr NativeFieldInfoPtr_cs;

		// Token: 0x04001632 RID: 5682
		private static readonly IntPtr NativeFieldInfoPtr_KSs;

		// Token: 0x04001633 RID: 5683
		private static readonly IntPtr NativeFieldInfoPtr_KSpointer;

		// Token: 0x04001634 RID: 5684
		private static readonly IntPtr NativeMethodInfoPtr_get_lastDepth_Public_get_Int32_0;

		// Token: 0x04001635 RID: 5685
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Asttree_ConstraintStruct_0;

		// Token: 0x04001636 RID: 5686
		private static readonly IntPtr NativeMethodInfoPtr_EndElement_Public_Virtual_Boolean_String_String_0;

		// Token: 0x04001637 RID: 5687
		private static readonly IntPtr NativeMethodInfoPtr_PushKS_Public_Int32_Int32_Int32_0;

		// Token: 0x04001638 RID: 5688
		private static readonly IntPtr NativeMethodInfoPtr_PopKS_Public_KeySequence_0;
	}
}
