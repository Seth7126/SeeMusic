using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

// Token: 0x02000024 RID: 36
public class PopupIntList : PropertyAttribute
{
	// Token: 0x060001ED RID: 493 RVA: 0x00009F0C File Offset: 0x0000810C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115657, XrefRangeEnd = 1115659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PopupIntList(Il2CppStructArray<int> list)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PopupIntList>.NativeClassPtr))
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupIntList.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x1700009D RID: 157
	// (get) Token: 0x060001EE RID: 494 RVA: 0x00009F70 File Offset: 0x00008170
	// (set) Token: 0x060001EF RID: 495 RVA: 0x00009FC8 File Offset: 0x000081C8
	public unsafe Il2CppStructArray<int> List
	{
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupIntList.NativeMethodInfoPtr_get_List_Public_get_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupIntList.NativeMethodInfoPtr_set_List_Private_set_Void_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x0000A024 File Offset: 0x00008224
	// Note: this type is marked as 'beforefieldinit'.
	static PopupIntList()
	{
		Il2CppClassPointerStore<PopupIntList>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "PopupIntList");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PopupIntList>.NativeClassPtr);
		PopupIntList.NativeFieldInfoPtr_showLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupIntList>.NativeClassPtr, "showLabel");
		PopupIntList.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupIntList>.NativeClassPtr, "<List>k__BackingField");
		PopupIntList.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupIntList>.NativeClassPtr, 100663476);
		PopupIntList.NativeMethodInfoPtr_get_List_Public_get_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupIntList>.NativeClassPtr, 100663477);
		PopupIntList.NativeMethodInfoPtr_set_List_Private_set_Void_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupIntList>.NativeClassPtr, 100663478);
	}

	// Token: 0x060001F1 RID: 497 RVA: 0x00009324 File Offset: 0x00007524
	public PopupIntList(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x1700009B RID: 155
	// (get) Token: 0x060001F2 RID: 498 RVA: 0x0000A0B8 File Offset: 0x000082B8
	// (set) Token: 0x060001F3 RID: 499 RVA: 0x0000A0E0 File Offset: 0x000082E0
	public unsafe bool showLabel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupIntList.NativeFieldInfoPtr_showLabel);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupIntList.NativeFieldInfoPtr_showLabel)) = value;
		}
	}

	// Token: 0x1700009C RID: 156
	// (get) Token: 0x060001F4 RID: 500 RVA: 0x0000A104 File Offset: 0x00008304
	// (set) Token: 0x060001F5 RID: 501 RVA: 0x0000A138 File Offset: 0x00008338
	public unsafe Il2CppStructArray<int> field_Private_Il2CppStructArray_1_Int32_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupIntList.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Int32_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupIntList.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x0400014C RID: 332
	private static readonly IntPtr NativeFieldInfoPtr_showLabel;

	// Token: 0x0400014D RID: 333
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Int32_0;

	// Token: 0x0400014E RID: 334
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Int32_0;

	// Token: 0x0400014F RID: 335
	private static readonly IntPtr NativeMethodInfoPtr_get_List_Public_get_Il2CppStructArray_1_Int32_0;

	// Token: 0x04000150 RID: 336
	private static readonly IntPtr NativeMethodInfoPtr_set_List_Private_set_Void_Il2CppStructArray_1_Int32_0;

	// Token: 0x02000025 RID: 37
	public sealed class GetIntList : MulticastDelegate
	{
		// Token: 0x060001F6 RID: 502 RVA: 0x0000A160 File Offset: 0x00008360
		[CallerCount(56)]
		[CachedScanResults(RefRangeStart = 517771, RefRangeEnd = 517827, XrefRangeStart = 517771, XrefRangeEnd = 517827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GetIntList(global::Il2CppSystem.Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PopupIntList.GetIntList>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupIntList.GetIntList.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x0000A1D8 File Offset: 0x000083D8
		[CallerCount(0)]
		public unsafe Il2CppStructArray<int> Invoke()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupIntList.GetIntList.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x0000A230 File Offset: 0x00008430
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BeginInvoke(AsyncCallback callback, global::Il2CppSystem.Object @object)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupIntList.GetIntList.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0000A2B8 File Offset: 0x000084B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<int> EndInvoke(IAsyncResult result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupIntList.GetIntList.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Il2CppStructArray_1_Int32_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
			}
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0000A328 File Offset: 0x00008528
		// Note: this type is marked as 'beforefieldinit'.
		static GetIntList()
		{
			Il2CppClassPointerStore<PopupIntList.GetIntList>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PopupIntList>.NativeClassPtr, "GetIntList");
			PopupIntList.GetIntList.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupIntList.GetIntList>.NativeClassPtr, 100663479);
			PopupIntList.GetIntList.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupIntList.GetIntList>.NativeClassPtr, 100663480);
			PopupIntList.GetIntList.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupIntList.GetIntList>.NativeClassPtr, 100663481);
			PopupIntList.GetIntList.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Il2CppStructArray_1_Int32_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupIntList.GetIntList>.NativeClassPtr, 100663482);
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000A399 File Offset: 0x00008599
		public GetIntList(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000A3A2 File Offset: 0x000085A2
		public static implicit operator PopupIntList.GetIntList(Func<Il2CppStructArray<int>> A_0)
		{
			return DelegateSupport.ConvertDelegate<PopupIntList.GetIntList>(A_0);
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000A3AA File Offset: 0x000085AA
		public static PopupIntList.GetIntList operator +(PopupIntList.GetIntList A_0, PopupIntList.GetIntList A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<PopupIntList.GetIntList>();
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0000A3B8 File Offset: 0x000085B8
		public static PopupIntList.GetIntList operator -(PopupIntList.GetIntList A_0, PopupIntList.GetIntList A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<PopupIntList.GetIntList>();
			}
			return delegate2;
		}

		// Token: 0x04000151 RID: 337
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000152 RID: 338
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000153 RID: 339
		private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0;

		// Token: 0x04000154 RID: 340
		private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Il2CppStructArray_1_Int32_IAsyncResult_0;
	}
}
