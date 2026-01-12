using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Dynamic
{
	// Token: 0x02000333 RID: 819
	public class ExpandoClass : Object
	{
		// Token: 0x06001AB0 RID: 6832 RVA: 0x00095C18 File Offset: 0x00093E18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873507, XrefRangeEnd = 873512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExpandoClass()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpandoClass>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoClass.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AB1 RID: 6833 RVA: 0x00095C64 File Offset: 0x00093E64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873512, XrefRangeEnd = 873514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExpandoClass(Il2CppStringArray keys, int hashCode)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpandoClass>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(keys);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hashCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoClass.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStringArray_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AB2 RID: 6834 RVA: 0x00095CDC File Offset: 0x00093EDC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 873568, RefRangeEnd = 873571, XrefRangeStart = 873514, XrefRangeEnd = 873568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExpandoClass FindNewClass(string newKey)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(newKey);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoClass.NativeMethodInfoPtr_FindNewClass_Internal_ExpandoClass_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExpandoClass>(intPtr3) : null;
			}
		}

		// Token: 0x06001AB3 RID: 6835 RVA: 0x00095D4C File Offset: 0x00093F4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873571, XrefRangeEnd = 873590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<WeakReference> GetTransitionList(int hashCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hashCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoClass.NativeMethodInfoPtr_GetTransitionList_Private_List_1_WeakReference_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<WeakReference>>(intPtr3) : null;
			}
		}

		// Token: 0x06001AB4 RID: 6836 RVA: 0x00095DB4 File Offset: 0x00093FB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873590, XrefRangeEnd = 873604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetValueIndex(string name, bool caseInsensitive, ExpandoObject obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref caseInsensitive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoClass.NativeMethodInfoPtr_GetValueIndex_Internal_Int32_String_Boolean_ExpandoObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001AB5 RID: 6837 RVA: 0x00095E48 File Offset: 0x00094048
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 873606, RefRangeEnd = 873622, XrefRangeStart = 873604, XrefRangeEnd = 873606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetValueIndexCaseSensitive(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoClass.NativeMethodInfoPtr_GetValueIndexCaseSensitive_Internal_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001AB6 RID: 6838 RVA: 0x00095EB0 File Offset: 0x000940B0
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 873626, RefRangeEnd = 873634, XrefRangeStart = 873622, XrefRangeEnd = 873626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetValueIndexCaseInsensitive(string name, ExpandoObject obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoClass.NativeMethodInfoPtr_GetValueIndexCaseInsensitive_Private_Int32_String_ExpandoObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x06001AB7 RID: 6839 RVA: 0x00095F30 File Offset: 0x00094130
		public unsafe Il2CppStringArray Keys
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpandoClass.NativeMethodInfoPtr_get_Keys_Internal_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x06001AB8 RID: 6840 RVA: 0x00095F88 File Offset: 0x00094188
		// Note: this type is marked as 'beforefieldinit'.
		static ExpandoClass()
		{
			Il2CppClassPointerStore<ExpandoClass>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Dynamic", "ExpandoClass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpandoClass>.NativeClassPtr);
			ExpandoClass.NativeFieldInfoPtr__keys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoClass>.NativeClassPtr, "_keys");
			ExpandoClass.NativeFieldInfoPtr__hashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoClass>.NativeClassPtr, "_hashCode");
			ExpandoClass.NativeFieldInfoPtr__transitions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoClass>.NativeClassPtr, "_transitions");
			ExpandoClass.NativeFieldInfoPtr_Empty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpandoClass>.NativeClassPtr, "Empty");
			ExpandoClass.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoClass>.NativeClassPtr, 100666578);
			ExpandoClass.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStringArray_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoClass>.NativeClassPtr, 100666579);
			ExpandoClass.NativeMethodInfoPtr_FindNewClass_Internal_ExpandoClass_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoClass>.NativeClassPtr, 100666580);
			ExpandoClass.NativeMethodInfoPtr_GetTransitionList_Private_List_1_WeakReference_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoClass>.NativeClassPtr, 100666581);
			ExpandoClass.NativeMethodInfoPtr_GetValueIndex_Internal_Int32_String_Boolean_ExpandoObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoClass>.NativeClassPtr, 100666582);
			ExpandoClass.NativeMethodInfoPtr_GetValueIndexCaseSensitive_Internal_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoClass>.NativeClassPtr, 100666583);
			ExpandoClass.NativeMethodInfoPtr_GetValueIndexCaseInsensitive_Private_Int32_String_ExpandoObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoClass>.NativeClassPtr, 100666584);
			ExpandoClass.NativeMethodInfoPtr_get_Keys_Internal_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpandoClass>.NativeClassPtr, 100666585);
		}

		// Token: 0x06001AB9 RID: 6841 RVA: 0x00002075 File Offset: 0x00000275
		public ExpandoClass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x06001ABA RID: 6842 RVA: 0x000960A8 File Offset: 0x000942A8
		// (set) Token: 0x06001ABB RID: 6843 RVA: 0x000960DC File Offset: 0x000942DC
		public unsafe Il2CppStringArray _keys
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoClass.NativeFieldInfoPtr__keys);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoClass.NativeFieldInfoPtr__keys), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x06001ABC RID: 6844 RVA: 0x00096104 File Offset: 0x00094304
		// (set) Token: 0x06001ABD RID: 6845 RVA: 0x0009612C File Offset: 0x0009432C
		public unsafe int _hashCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoClass.NativeFieldInfoPtr__hashCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoClass.NativeFieldInfoPtr__hashCode)) = value;
			}
		}

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x06001ABE RID: 6846 RVA: 0x00096150 File Offset: 0x00094350
		// (set) Token: 0x06001ABF RID: 6847 RVA: 0x00096184 File Offset: 0x00094384
		public unsafe Dictionary<int, List<WeakReference>> _transitions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoClass.NativeFieldInfoPtr__transitions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, List<WeakReference>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpandoClass.NativeFieldInfoPtr__transitions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x06001AC0 RID: 6848 RVA: 0x000961AC File Offset: 0x000943AC
		// (set) Token: 0x06001AC1 RID: 6849 RVA: 0x000961D7 File Offset: 0x000943D7
		public unsafe static ExpandoClass Empty
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExpandoClass.NativeFieldInfoPtr_Empty, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExpandoClass>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExpandoClass.NativeFieldInfoPtr_Empty, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040011F6 RID: 4598
		private static readonly IntPtr NativeFieldInfoPtr__keys;

		// Token: 0x040011F7 RID: 4599
		private static readonly IntPtr NativeFieldInfoPtr__hashCode;

		// Token: 0x040011F8 RID: 4600
		private static readonly IntPtr NativeFieldInfoPtr__transitions;

		// Token: 0x040011F9 RID: 4601
		private static readonly IntPtr NativeFieldInfoPtr_Empty;

		// Token: 0x040011FA RID: 4602
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x040011FB RID: 4603
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStringArray_Int32_0;

		// Token: 0x040011FC RID: 4604
		private static readonly IntPtr NativeMethodInfoPtr_FindNewClass_Internal_ExpandoClass_String_0;

		// Token: 0x040011FD RID: 4605
		private static readonly IntPtr NativeMethodInfoPtr_GetTransitionList_Private_List_1_WeakReference_Int32_0;

		// Token: 0x040011FE RID: 4606
		private static readonly IntPtr NativeMethodInfoPtr_GetValueIndex_Internal_Int32_String_Boolean_ExpandoObject_0;

		// Token: 0x040011FF RID: 4607
		private static readonly IntPtr NativeMethodInfoPtr_GetValueIndexCaseSensitive_Internal_Int32_String_0;

		// Token: 0x04001200 RID: 4608
		private static readonly IntPtr NativeMethodInfoPtr_GetValueIndexCaseInsensitive_Private_Int32_String_ExpandoObject_0;

		// Token: 0x04001201 RID: 4609
		private static readonly IntPtr NativeMethodInfoPtr_get_Keys_Internal_get_Il2CppStringArray_0;
	}
}
