using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200014C RID: 332
	public class AxisElement : Object
	{
		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x06001A61 RID: 6753 RVA: 0x00092804 File Offset: 0x00090A04
		public unsafe DoubleLinkAxis CurNode
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AxisElement.NativeMethodInfoPtr_get_CurNode_Internal_get_DoubleLinkAxis_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DoubleLinkAxis>(intPtr3) : null;
			}
		}

		// Token: 0x06001A62 RID: 6754 RVA: 0x0009285C File Offset: 0x00090A5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 521775, XrefRangeEnd = 521777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AxisElement(DoubleLinkAxis node, int depth)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AxisElement>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AxisElement.NativeMethodInfoPtr__ctor_Internal_Void_DoubleLinkAxis_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A63 RID: 6755 RVA: 0x000928D4 File Offset: 0x00090AD4
		[CallerCount(0)]
		public unsafe void SetDepth(int depth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref depth;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AxisElement.NativeMethodInfoPtr_SetDepth_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001A64 RID: 6756 RVA: 0x00092928 File Offset: 0x00090B28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 521777, XrefRangeEnd = 521778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveToParent(int depth, ForwardAxis parent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref depth;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AxisElement.NativeMethodInfoPtr_MoveToParent_Internal_Void_Int32_ForwardAxis_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A65 RID: 6757 RVA: 0x00092994 File Offset: 0x00090B94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 521780, RefRangeEnd = 521781, XrefRangeStart = 521778, XrefRangeEnd = 521780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveToChild(string name, string param_2, int depth, ForwardAxis parent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AxisElement.NativeMethodInfoPtr_MoveToChild_Internal_Boolean_String_String_Int32_ForwardAxis_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001A66 RID: 6758 RVA: 0x00092A40 File Offset: 0x00090C40
		// Note: this type is marked as 'beforefieldinit'.
		static AxisElement()
		{
			Il2CppClassPointerStore<AxisElement>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "AxisElement");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AxisElement>.NativeClassPtr);
			AxisElement.NativeFieldInfoPtr_curNode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AxisElement>.NativeClassPtr, "curNode");
			AxisElement.NativeFieldInfoPtr_rootDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AxisElement>.NativeClassPtr, "rootDepth");
			AxisElement.NativeFieldInfoPtr_curDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AxisElement>.NativeClassPtr, "curDepth");
			AxisElement.NativeFieldInfoPtr_isMatch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AxisElement>.NativeClassPtr, "isMatch");
			AxisElement.NativeMethodInfoPtr_get_CurNode_Internal_get_DoubleLinkAxis_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AxisElement>.NativeClassPtr, 100667002);
			AxisElement.NativeMethodInfoPtr__ctor_Internal_Void_DoubleLinkAxis_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AxisElement>.NativeClassPtr, 100667003);
			AxisElement.NativeMethodInfoPtr_SetDepth_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AxisElement>.NativeClassPtr, 100667004);
			AxisElement.NativeMethodInfoPtr_MoveToParent_Internal_Void_Int32_ForwardAxis_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AxisElement>.NativeClassPtr, 100667005);
			AxisElement.NativeMethodInfoPtr_MoveToChild_Internal_Boolean_String_String_Int32_ForwardAxis_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AxisElement>.NativeClassPtr, 100667006);
		}

		// Token: 0x06001A67 RID: 6759 RVA: 0x000021EC File Offset: 0x000003EC
		public AxisElement(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x06001A68 RID: 6760 RVA: 0x00092B24 File Offset: 0x00090D24
		// (set) Token: 0x06001A69 RID: 6761 RVA: 0x00092B58 File Offset: 0x00090D58
		public unsafe DoubleLinkAxis curNode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AxisElement.NativeFieldInfoPtr_curNode);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DoubleLinkAxis>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AxisElement.NativeFieldInfoPtr_curNode), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x06001A6A RID: 6762 RVA: 0x00092B80 File Offset: 0x00090D80
		// (set) Token: 0x06001A6B RID: 6763 RVA: 0x00092BA8 File Offset: 0x00090DA8
		public unsafe int rootDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AxisElement.NativeFieldInfoPtr_rootDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AxisElement.NativeFieldInfoPtr_rootDepth)) = value;
			}
		}

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x06001A6C RID: 6764 RVA: 0x00092BCC File Offset: 0x00090DCC
		// (set) Token: 0x06001A6D RID: 6765 RVA: 0x00092BF4 File Offset: 0x00090DF4
		public unsafe int curDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AxisElement.NativeFieldInfoPtr_curDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AxisElement.NativeFieldInfoPtr_curDepth)) = value;
			}
		}

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06001A6E RID: 6766 RVA: 0x00092C18 File Offset: 0x00090E18
		// (set) Token: 0x06001A6F RID: 6767 RVA: 0x00092C40 File Offset: 0x00090E40
		public unsafe bool isMatch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AxisElement.NativeFieldInfoPtr_isMatch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AxisElement.NativeFieldInfoPtr_isMatch)) = value;
			}
		}

		// Token: 0x04001570 RID: 5488
		private static readonly IntPtr NativeFieldInfoPtr_curNode;

		// Token: 0x04001571 RID: 5489
		private static readonly IntPtr NativeFieldInfoPtr_rootDepth;

		// Token: 0x04001572 RID: 5490
		private static readonly IntPtr NativeFieldInfoPtr_curDepth;

		// Token: 0x04001573 RID: 5491
		private static readonly IntPtr NativeFieldInfoPtr_isMatch;

		// Token: 0x04001574 RID: 5492
		private static readonly IntPtr NativeMethodInfoPtr_get_CurNode_Internal_get_DoubleLinkAxis_0;

		// Token: 0x04001575 RID: 5493
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DoubleLinkAxis_Int32_0;

		// Token: 0x04001576 RID: 5494
		private static readonly IntPtr NativeMethodInfoPtr_SetDepth_Internal_Void_Int32_0;

		// Token: 0x04001577 RID: 5495
		private static readonly IntPtr NativeMethodInfoPtr_MoveToParent_Internal_Void_Int32_ForwardAxis_0;

		// Token: 0x04001578 RID: 5496
		private static readonly IntPtr NativeMethodInfoPtr_MoveToChild_Internal_Boolean_String_String_Int32_ForwardAxis_0;
	}
}
