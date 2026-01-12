using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200014E RID: 334
	public class ActiveAxis : Object
	{
		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x06001A81 RID: 6785 RVA: 0x000932A0 File Offset: 0x000914A0
		public unsafe int CurrentDepth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActiveAxis.NativeMethodInfoPtr_get_CurrentDepth_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A82 RID: 6786 RVA: 0x000932F0 File Offset: 0x000914F0
		[CallerCount(0)]
		public unsafe void Reactivate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActiveAxis.NativeMethodInfoPtr_Reactivate_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A83 RID: 6787 RVA: 0x00093334 File Offset: 0x00091534
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 522079, RefRangeEnd = 522083, XrefRangeStart = 522056, XrefRangeEnd = 522079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ActiveAxis(Asttree axisTree)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ActiveAxis>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(axisTree);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActiveAxis.NativeMethodInfoPtr__ctor_Internal_Void_Asttree_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001A84 RID: 6788 RVA: 0x00093398 File Offset: 0x00091598
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 522088, RefRangeEnd = 522092, XrefRangeStart = 522083, XrefRangeEnd = 522088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveToStartElement(string localname, string param_2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActiveAxis.NativeMethodInfoPtr_MoveToStartElement_Public_Boolean_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001A85 RID: 6789 RVA: 0x00093418 File Offset: 0x00091618
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 522092, XrefRangeEnd = 522096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool EndElement(string localname, string param_2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ActiveAxis.NativeMethodInfoPtr_EndElement_Public_Virtual_New_Boolean_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001A86 RID: 6790 RVA: 0x000934A4 File Offset: 0x000916A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 522100, RefRangeEnd = 522102, XrefRangeStart = 522096, XrefRangeEnd = 522100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveToAttribute(string localname, string param_2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActiveAxis.NativeMethodInfoPtr_MoveToAttribute_Public_Boolean_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001A87 RID: 6791 RVA: 0x00093524 File Offset: 0x00091724
		// Note: this type is marked as 'beforefieldinit'.
		static ActiveAxis()
		{
			Il2CppClassPointerStore<ActiveAxis>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "ActiveAxis");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ActiveAxis>.NativeClassPtr);
			ActiveAxis.NativeFieldInfoPtr__currentDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActiveAxis>.NativeClassPtr, "_currentDepth");
			ActiveAxis.NativeFieldInfoPtr__isActive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActiveAxis>.NativeClassPtr, "_isActive");
			ActiveAxis.NativeFieldInfoPtr__axisTree = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActiveAxis>.NativeClassPtr, "_axisTree");
			ActiveAxis.NativeFieldInfoPtr__axisStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActiveAxis>.NativeClassPtr, "_axisStack");
			ActiveAxis.NativeMethodInfoPtr_get_CurrentDepth_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActiveAxis>.NativeClassPtr, 100667016);
			ActiveAxis.NativeMethodInfoPtr_Reactivate_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActiveAxis>.NativeClassPtr, 100667017);
			ActiveAxis.NativeMethodInfoPtr__ctor_Internal_Void_Asttree_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActiveAxis>.NativeClassPtr, 100667018);
			ActiveAxis.NativeMethodInfoPtr_MoveToStartElement_Public_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActiveAxis>.NativeClassPtr, 100667019);
			ActiveAxis.NativeMethodInfoPtr_EndElement_Public_Virtual_New_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActiveAxis>.NativeClassPtr, 100667020);
			ActiveAxis.NativeMethodInfoPtr_MoveToAttribute_Public_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActiveAxis>.NativeClassPtr, 100667021);
		}

		// Token: 0x06001A88 RID: 6792 RVA: 0x000021EC File Offset: 0x000003EC
		public ActiveAxis(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x06001A89 RID: 6793 RVA: 0x0009361C File Offset: 0x0009181C
		// (set) Token: 0x06001A8A RID: 6794 RVA: 0x00093644 File Offset: 0x00091844
		public unsafe int _currentDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActiveAxis.NativeFieldInfoPtr__currentDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActiveAxis.NativeFieldInfoPtr__currentDepth)) = value;
			}
		}

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x06001A8B RID: 6795 RVA: 0x00093668 File Offset: 0x00091868
		// (set) Token: 0x06001A8C RID: 6796 RVA: 0x00093690 File Offset: 0x00091890
		public unsafe bool _isActive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActiveAxis.NativeFieldInfoPtr__isActive);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActiveAxis.NativeFieldInfoPtr__isActive)) = value;
			}
		}

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x06001A8D RID: 6797 RVA: 0x000936B4 File Offset: 0x000918B4
		// (set) Token: 0x06001A8E RID: 6798 RVA: 0x000936E8 File Offset: 0x000918E8
		public unsafe Asttree _axisTree
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActiveAxis.NativeFieldInfoPtr__axisTree);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Asttree>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActiveAxis.NativeFieldInfoPtr__axisTree), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x06001A8F RID: 6799 RVA: 0x00093710 File Offset: 0x00091910
		// (set) Token: 0x06001A90 RID: 6800 RVA: 0x00093744 File Offset: 0x00091944
		public unsafe ArrayList _axisStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActiveAxis.NativeFieldInfoPtr__axisStack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActiveAxis.NativeFieldInfoPtr__axisStack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001585 RID: 5509
		private static readonly IntPtr NativeFieldInfoPtr__currentDepth;

		// Token: 0x04001586 RID: 5510
		private static readonly IntPtr NativeFieldInfoPtr__isActive;

		// Token: 0x04001587 RID: 5511
		private static readonly IntPtr NativeFieldInfoPtr__axisTree;

		// Token: 0x04001588 RID: 5512
		private static readonly IntPtr NativeFieldInfoPtr__axisStack;

		// Token: 0x04001589 RID: 5513
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentDepth_Public_get_Int32_0;

		// Token: 0x0400158A RID: 5514
		private static readonly IntPtr NativeMethodInfoPtr_Reactivate_Internal_Void_0;

		// Token: 0x0400158B RID: 5515
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Asttree_0;

		// Token: 0x0400158C RID: 5516
		private static readonly IntPtr NativeMethodInfoPtr_MoveToStartElement_Public_Boolean_String_String_0;

		// Token: 0x0400158D RID: 5517
		private static readonly IntPtr NativeMethodInfoPtr_EndElement_Public_Virtual_New_Boolean_String_String_0;

		// Token: 0x0400158E RID: 5518
		private static readonly IntPtr NativeMethodInfoPtr_MoveToAttribute_Public_Boolean_String_String_0;
	}
}
