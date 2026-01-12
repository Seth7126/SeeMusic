using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using MS.Internal.Xml.XPath;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000151 RID: 337
	public class Asttree : Object
	{
		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x06001AAB RID: 6827 RVA: 0x00093EB8 File Offset: 0x000920B8
		public unsafe ArrayList SubtreeArray
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Asttree.NativeMethodInfoPtr_get_SubtreeArray_Internal_get_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr3) : null;
			}
		}

		// Token: 0x06001AAC RID: 6828 RVA: 0x00093F10 File Offset: 0x00092110
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 522139, RefRangeEnd = 522140, XrefRangeStart = 522135, XrefRangeEnd = 522139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Asttree(string xPath, bool isField, XmlNamespaceManager nsmgr)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Asttree>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(xPath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isField;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nsmgr);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Asttree.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_XmlNamespaceManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AAD RID: 6829 RVA: 0x00093FA0 File Offset: 0x000921A0
		[CallerCount(0)]
		public unsafe static bool IsNameTest(Axis ast)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ast);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Asttree.NativeMethodInfoPtr_IsNameTest_Private_Static_Boolean_Axis_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001AAE RID: 6830 RVA: 0x00093FF8 File Offset: 0x000921F8
		[CallerCount(0)]
		public unsafe static bool IsAttribute(Axis ast)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ast);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Asttree.NativeMethodInfoPtr_IsAttribute_Internal_Static_Boolean_Axis_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001AAF RID: 6831 RVA: 0x00094050 File Offset: 0x00092250
		[CallerCount(0)]
		public unsafe static bool IsDescendantOrSelf(Axis ast)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ast);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Asttree.NativeMethodInfoPtr_IsDescendantOrSelf_Private_Static_Boolean_Axis_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001AB0 RID: 6832 RVA: 0x000940A8 File Offset: 0x000922A8
		[CallerCount(0)]
		public unsafe static bool IsSelf(Axis ast)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ast);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Asttree.NativeMethodInfoPtr_IsSelf_Internal_Static_Boolean_Axis_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001AB1 RID: 6833 RVA: 0x00094100 File Offset: 0x00092300
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 522208, RefRangeEnd = 522210, XrefRangeStart = 522140, XrefRangeEnd = 522208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileXPath(string xPath, bool isField, XmlNamespaceManager nsmgr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(xPath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isField;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nsmgr);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Asttree.NativeMethodInfoPtr_CompileXPath_Public_Void_String_Boolean_XmlNamespaceManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AB2 RID: 6834 RVA: 0x00094184 File Offset: 0x00092384
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 522213, RefRangeEnd = 522215, XrefRangeStart = 522210, XrefRangeEnd = 522213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetURN(Axis axis, XmlNamespaceManager nsmgr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(axis);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nsmgr);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Asttree.NativeMethodInfoPtr_SetURN_Private_Void_Axis_XmlNamespaceManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AB3 RID: 6835 RVA: 0x000941F8 File Offset: 0x000923F8
		// Note: this type is marked as 'beforefieldinit'.
		static Asttree()
		{
			Il2CppClassPointerStore<Asttree>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "Asttree");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Asttree>.NativeClassPtr);
			Asttree.NativeFieldInfoPtr__fAxisArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Asttree>.NativeClassPtr, "_fAxisArray");
			Asttree.NativeFieldInfoPtr__xpathexpr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Asttree>.NativeClassPtr, "_xpathexpr");
			Asttree.NativeFieldInfoPtr__isField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Asttree>.NativeClassPtr, "_isField");
			Asttree.NativeFieldInfoPtr__nsmgr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Asttree>.NativeClassPtr, "_nsmgr");
			Asttree.NativeMethodInfoPtr_get_SubtreeArray_Internal_get_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Asttree>.NativeClassPtr, 100667032);
			Asttree.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_XmlNamespaceManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Asttree>.NativeClassPtr, 100667033);
			Asttree.NativeMethodInfoPtr_IsNameTest_Private_Static_Boolean_Axis_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Asttree>.NativeClassPtr, 100667034);
			Asttree.NativeMethodInfoPtr_IsAttribute_Internal_Static_Boolean_Axis_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Asttree>.NativeClassPtr, 100667035);
			Asttree.NativeMethodInfoPtr_IsDescendantOrSelf_Private_Static_Boolean_Axis_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Asttree>.NativeClassPtr, 100667036);
			Asttree.NativeMethodInfoPtr_IsSelf_Internal_Static_Boolean_Axis_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Asttree>.NativeClassPtr, 100667037);
			Asttree.NativeMethodInfoPtr_CompileXPath_Public_Void_String_Boolean_XmlNamespaceManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Asttree>.NativeClassPtr, 100667038);
			Asttree.NativeMethodInfoPtr_SetURN_Private_Void_Axis_XmlNamespaceManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Asttree>.NativeClassPtr, 100667039);
		}

		// Token: 0x06001AB4 RID: 6836 RVA: 0x000021EC File Offset: 0x000003EC
		public Asttree(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x06001AB5 RID: 6837 RVA: 0x00094318 File Offset: 0x00092518
		// (set) Token: 0x06001AB6 RID: 6838 RVA: 0x0009434C File Offset: 0x0009254C
		public unsafe ArrayList _fAxisArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Asttree.NativeFieldInfoPtr__fAxisArray);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Asttree.NativeFieldInfoPtr__fAxisArray), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x06001AB7 RID: 6839 RVA: 0x00094374 File Offset: 0x00092574
		// (set) Token: 0x06001AB8 RID: 6840 RVA: 0x0009439D File Offset: 0x0009259D
		public unsafe string _xpathexpr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Asttree.NativeFieldInfoPtr__xpathexpr);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Asttree.NativeFieldInfoPtr__xpathexpr), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x06001AB9 RID: 6841 RVA: 0x000943C4 File Offset: 0x000925C4
		// (set) Token: 0x06001ABA RID: 6842 RVA: 0x000943EC File Offset: 0x000925EC
		public unsafe bool _isField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Asttree.NativeFieldInfoPtr__isField);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Asttree.NativeFieldInfoPtr__isField)) = value;
			}
		}

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x06001ABB RID: 6843 RVA: 0x00094410 File Offset: 0x00092610
		// (set) Token: 0x06001ABC RID: 6844 RVA: 0x00094444 File Offset: 0x00092644
		public unsafe XmlNamespaceManager _nsmgr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Asttree.NativeFieldInfoPtr__nsmgr);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlNamespaceManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Asttree.NativeFieldInfoPtr__nsmgr), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400159F RID: 5535
		private static readonly IntPtr NativeFieldInfoPtr__fAxisArray;

		// Token: 0x040015A0 RID: 5536
		private static readonly IntPtr NativeFieldInfoPtr__xpathexpr;

		// Token: 0x040015A1 RID: 5537
		private static readonly IntPtr NativeFieldInfoPtr__isField;

		// Token: 0x040015A2 RID: 5538
		private static readonly IntPtr NativeFieldInfoPtr__nsmgr;

		// Token: 0x040015A3 RID: 5539
		private static readonly IntPtr NativeMethodInfoPtr_get_SubtreeArray_Internal_get_ArrayList_0;

		// Token: 0x040015A4 RID: 5540
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_XmlNamespaceManager_0;

		// Token: 0x040015A5 RID: 5541
		private static readonly IntPtr NativeMethodInfoPtr_IsNameTest_Private_Static_Boolean_Axis_0;

		// Token: 0x040015A6 RID: 5542
		private static readonly IntPtr NativeMethodInfoPtr_IsAttribute_Internal_Static_Boolean_Axis_0;

		// Token: 0x040015A7 RID: 5543
		private static readonly IntPtr NativeMethodInfoPtr_IsDescendantOrSelf_Private_Static_Boolean_Axis_0;

		// Token: 0x040015A8 RID: 5544
		private static readonly IntPtr NativeMethodInfoPtr_IsSelf_Internal_Static_Boolean_Axis_0;

		// Token: 0x040015A9 RID: 5545
		private static readonly IntPtr NativeMethodInfoPtr_CompileXPath_Public_Void_String_Boolean_XmlNamespaceManager_0;

		// Token: 0x040015AA RID: 5546
		private static readonly IntPtr NativeMethodInfoPtr_SetURN_Private_Void_Axis_XmlNamespaceManager_0;
	}
}
