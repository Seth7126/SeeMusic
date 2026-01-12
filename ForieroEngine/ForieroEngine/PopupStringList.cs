using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

// Token: 0x02000026 RID: 38
public class PopupStringList : PropertyAttribute
{
	// Token: 0x060001FF RID: 511 RVA: 0x0000A3CC File Offset: 0x000085CC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PopupStringList(Il2CppStringArray list)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PopupStringList>.NativeClassPtr))
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupStringList.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x1700009F RID: 159
	// (get) Token: 0x06000200 RID: 512 RVA: 0x0000A430 File Offset: 0x00008630
	// (set) Token: 0x06000201 RID: 513 RVA: 0x0000A488 File Offset: 0x00008688
	public unsafe Il2CppStringArray List
	{
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupStringList.NativeMethodInfoPtr_get_List_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupStringList.NativeMethodInfoPtr_set_List_Private_set_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06000202 RID: 514 RVA: 0x0000A4E4 File Offset: 0x000086E4
	// Note: this type is marked as 'beforefieldinit'.
	static PopupStringList()
	{
		Il2CppClassPointerStore<PopupStringList>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "PopupStringList");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PopupStringList>.NativeClassPtr);
		PopupStringList.NativeFieldInfoPtr_field_Private_Il2CppStringArray_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupStringList>.NativeClassPtr, "<List>k__BackingField");
		PopupStringList.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupStringList>.NativeClassPtr, 100663483);
		PopupStringList.NativeMethodInfoPtr_get_List_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupStringList>.NativeClassPtr, 100663484);
		PopupStringList.NativeMethodInfoPtr_set_List_Private_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupStringList>.NativeClassPtr, 100663485);
	}

	// Token: 0x06000203 RID: 515 RVA: 0x00009324 File Offset: 0x00007524
	public PopupStringList(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x1700009E RID: 158
	// (get) Token: 0x06000204 RID: 516 RVA: 0x0000A564 File Offset: 0x00008764
	// (set) Token: 0x06000205 RID: 517 RVA: 0x0000A598 File Offset: 0x00008798
	public unsafe Il2CppStringArray field_Private_Il2CppStringArray_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupStringList.NativeFieldInfoPtr_field_Private_Il2CppStringArray_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupStringList.NativeFieldInfoPtr_field_Private_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04000155 RID: 341
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStringArray_0;

	// Token: 0x04000156 RID: 342
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_0;

	// Token: 0x04000157 RID: 343
	private static readonly IntPtr NativeMethodInfoPtr_get_List_Public_get_Il2CppStringArray_0;

	// Token: 0x04000158 RID: 344
	private static readonly IntPtr NativeMethodInfoPtr_set_List_Private_set_Void_Il2CppStringArray_0;

	// Token: 0x02000027 RID: 39
	public sealed class GetStringList : MulticastDelegate
	{
		// Token: 0x06000206 RID: 518 RVA: 0x0000A5C0 File Offset: 0x000087C0
		[CallerCount(56)]
		[CachedScanResults(RefRangeStart = 517771, RefRangeEnd = 517827, XrefRangeStart = 517771, XrefRangeEnd = 517827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GetStringList(global::Il2CppSystem.Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PopupStringList.GetStringList>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupStringList.GetStringList.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0000A638 File Offset: 0x00008838
		[CallerCount(0)]
		public unsafe Il2CppStringArray Invoke()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupStringList.GetStringList.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0000A690 File Offset: 0x00008890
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupStringList.GetStringList.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0000A718 File Offset: 0x00008918
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray EndInvoke(IAsyncResult result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupStringList.GetStringList.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Il2CppStringArray_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0000A788 File Offset: 0x00008988
		// Note: this type is marked as 'beforefieldinit'.
		static GetStringList()
		{
			Il2CppClassPointerStore<PopupStringList.GetStringList>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PopupStringList>.NativeClassPtr, "GetStringList");
			PopupStringList.GetStringList.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupStringList.GetStringList>.NativeClassPtr, 100663486);
			PopupStringList.GetStringList.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupStringList.GetStringList>.NativeClassPtr, 100663487);
			PopupStringList.GetStringList.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupStringList.GetStringList>.NativeClassPtr, 100663488);
			PopupStringList.GetStringList.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Il2CppStringArray_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupStringList.GetStringList>.NativeClassPtr, 100663489);
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0000A399 File Offset: 0x00008599
		public GetStringList(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0000A7F9 File Offset: 0x000089F9
		public static implicit operator PopupStringList.GetStringList(Func<Il2CppStringArray> A_0)
		{
			return DelegateSupport.ConvertDelegate<PopupStringList.GetStringList>(A_0);
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0000A801 File Offset: 0x00008A01
		public static PopupStringList.GetStringList operator +(PopupStringList.GetStringList A_0, PopupStringList.GetStringList A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<PopupStringList.GetStringList>();
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000A80F File Offset: 0x00008A0F
		public static PopupStringList.GetStringList operator -(PopupStringList.GetStringList A_0, PopupStringList.GetStringList A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<PopupStringList.GetStringList>();
			}
			return delegate2;
		}

		// Token: 0x04000159 RID: 345
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x0400015A RID: 346
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Il2CppStringArray_0;

		// Token: 0x0400015B RID: 347
		private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0;

		// Token: 0x0400015C RID: 348
		private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Il2CppStringArray_IAsyncResult_0;
	}
}
