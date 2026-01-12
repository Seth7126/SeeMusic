using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000CA RID: 202
	public class ErrorContext : Object
	{
		// Token: 0x0600090B RID: 2315 RVA: 0x00032534 File Offset: 0x00030734
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 889643, XrefRangeEnd = 889648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ErrorContext(Object originalObject, Object member, string path, Exception error)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ErrorContext>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(originalObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(path);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(error);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ErrorContext.NativeMethodInfoPtr__ctor_Internal_Void_Object_Object_String_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x0600090C RID: 2316 RVA: 0x000325E0 File Offset: 0x000307E0
		// (set) Token: 0x0600090D RID: 2317 RVA: 0x00032630 File Offset: 0x00030830
		public unsafe bool Traced
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ErrorContext.NativeMethodInfoPtr_get_Traced_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ErrorContext.NativeMethodInfoPtr_set_Traced_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x0600090E RID: 2318 RVA: 0x00032684 File Offset: 0x00030884
		public unsafe Exception Error
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ErrorContext.NativeMethodInfoPtr_get_Error_Public_get_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x000326DC File Offset: 0x000308DC
		public unsafe bool Handled
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ErrorContext.NativeMethodInfoPtr_get_Handled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x0003272C File Offset: 0x0003092C
		// Note: this type is marked as 'beforefieldinit'.
		static ErrorContext()
		{
			Il2CppClassPointerStore<ErrorContext>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "ErrorContext");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ErrorContext>.NativeClassPtr);
			ErrorContext.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ErrorContext>.NativeClassPtr, "<Traced>k__BackingField");
			ErrorContext.NativeFieldInfoPtr_field_Private_Exception_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ErrorContext>.NativeClassPtr, "<Error>k__BackingField");
			ErrorContext.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ErrorContext>.NativeClassPtr, "<OriginalObject>k__BackingField");
			ErrorContext.NativeFieldInfoPtr_field_Private_Object_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ErrorContext>.NativeClassPtr, "<Member>k__BackingField");
			ErrorContext.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ErrorContext>.NativeClassPtr, "<Path>k__BackingField");
			ErrorContext.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ErrorContext>.NativeClassPtr, "<Handled>k__BackingField");
			ErrorContext.NativeMethodInfoPtr__ctor_Internal_Void_Object_Object_String_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ErrorContext>.NativeClassPtr, 100664448);
			ErrorContext.NativeMethodInfoPtr_get_Traced_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ErrorContext>.NativeClassPtr, 100664449);
			ErrorContext.NativeMethodInfoPtr_set_Traced_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ErrorContext>.NativeClassPtr, 100664450);
			ErrorContext.NativeMethodInfoPtr_get_Error_Public_get_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ErrorContext>.NativeClassPtr, 100664451);
			ErrorContext.NativeMethodInfoPtr_get_Handled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ErrorContext>.NativeClassPtr, 100664452);
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x00002B3B File Offset: 0x00000D3B
		public ErrorContext(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000912 RID: 2322 RVA: 0x00032838 File Offset: 0x00030A38
		// (set) Token: 0x06000913 RID: 2323 RVA: 0x00032860 File Offset: 0x00030A60
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrorContext.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrorContext.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000914 RID: 2324 RVA: 0x00032884 File Offset: 0x00030A84
		// (set) Token: 0x06000915 RID: 2325 RVA: 0x000328B8 File Offset: 0x00030AB8
		public unsafe Exception field_Private_Exception_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrorContext.NativeFieldInfoPtr_field_Private_Exception_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrorContext.NativeFieldInfoPtr_field_Private_Exception_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000916 RID: 2326 RVA: 0x000328E0 File Offset: 0x00030AE0
		// (set) Token: 0x06000917 RID: 2327 RVA: 0x00032914 File Offset: 0x00030B14
		public unsafe Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrorContext.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrorContext.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000918 RID: 2328 RVA: 0x0003293C File Offset: 0x00030B3C
		// (set) Token: 0x06000919 RID: 2329 RVA: 0x00032970 File Offset: 0x00030B70
		public unsafe Object field_Private_Object_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrorContext.NativeFieldInfoPtr_field_Private_Object_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrorContext.NativeFieldInfoPtr_field_Private_Object_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x0600091A RID: 2330 RVA: 0x00032998 File Offset: 0x00030B98
		// (set) Token: 0x0600091B RID: 2331 RVA: 0x000329C1 File Offset: 0x00030BC1
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrorContext.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrorContext.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x0600091C RID: 2332 RVA: 0x000329E8 File Offset: 0x00030BE8
		// (set) Token: 0x0600091D RID: 2333 RVA: 0x00032A10 File Offset: 0x00030C10
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrorContext.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrorContext.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x040006FF RID: 1791
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000700 RID: 1792
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Exception_0;

		// Token: 0x04000701 RID: 1793
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04000702 RID: 1794
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_1;

		// Token: 0x04000703 RID: 1795
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04000704 RID: 1796
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x04000705 RID: 1797
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Object_Object_String_Exception_0;

		// Token: 0x04000706 RID: 1798
		private static readonly IntPtr NativeMethodInfoPtr_get_Traced_Internal_get_Boolean_0;

		// Token: 0x04000707 RID: 1799
		private static readonly IntPtr NativeMethodInfoPtr_set_Traced_Internal_set_Void_Boolean_0;

		// Token: 0x04000708 RID: 1800
		private static readonly IntPtr NativeMethodInfoPtr_get_Error_Public_get_Exception_0;

		// Token: 0x04000709 RID: 1801
		private static readonly IntPtr NativeMethodInfoPtr_get_Handled_Public_get_Boolean_0;
	}
}
