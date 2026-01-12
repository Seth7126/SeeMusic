using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.ExceptionServices;

namespace Il2CppMono.Net.Security
{
	// Token: 0x02000046 RID: 70
	public class AsyncProtocolResult : Object
	{
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x0000A640 File Offset: 0x00008840
		public unsafe int UserResult
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncProtocolResult.NativeMethodInfoPtr_get_UserResult_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x0000A690 File Offset: 0x00008890
		public unsafe ExceptionDispatchInfo Error
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncProtocolResult.NativeMethodInfoPtr_get_Error_Public_get_ExceptionDispatchInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExceptionDispatchInfo>(intPtr3) : null;
			}
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000A6E8 File Offset: 0x000088E8
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AsyncProtocolResult(int result)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsyncProtocolResult>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref result;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncProtocolResult.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000A748 File Offset: 0x00008948
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 52561, RefRangeEnd = 52573, XrefRangeStart = 52561, XrefRangeEnd = 52573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AsyncProtocolResult(ExceptionDispatchInfo error)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsyncProtocolResult>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(error);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncProtocolResult.NativeMethodInfoPtr__ctor_Public_Void_ExceptionDispatchInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000A7AC File Offset: 0x000089AC
		// Note: this type is marked as 'beforefieldinit'.
		static AsyncProtocolResult()
		{
			Il2CppClassPointerStore<AsyncProtocolResult>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Net.Security", "AsyncProtocolResult");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsyncProtocolResult>.NativeClassPtr);
			AsyncProtocolResult.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncProtocolResult>.NativeClassPtr, "<UserResult>k__BackingField");
			AsyncProtocolResult.NativeFieldInfoPtr_field_Private_ExceptionDispatchInfo_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncProtocolResult>.NativeClassPtr, "<Error>k__BackingField");
			AsyncProtocolResult.NativeMethodInfoPtr_get_UserResult_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncProtocolResult>.NativeClassPtr, 100663471);
			AsyncProtocolResult.NativeMethodInfoPtr_get_Error_Public_get_ExceptionDispatchInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncProtocolResult>.NativeClassPtr, 100663472);
			AsyncProtocolResult.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncProtocolResult>.NativeClassPtr, 100663473);
			AsyncProtocolResult.NativeMethodInfoPtr__ctor_Public_Void_ExceptionDispatchInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncProtocolResult>.NativeClassPtr, 100663474);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000257C File Offset: 0x0000077C
		public AsyncProtocolResult(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x0000A854 File Offset: 0x00008A54
		// (set) Token: 0x060001C7 RID: 455 RVA: 0x0000A87C File Offset: 0x00008A7C
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolResult.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolResult.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x0000A8A0 File Offset: 0x00008AA0
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x0000A8D4 File Offset: 0x00008AD4
		public unsafe ExceptionDispatchInfo field_Private_ExceptionDispatchInfo_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolResult.NativeFieldInfoPtr_field_Private_ExceptionDispatchInfo_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExceptionDispatchInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolResult.NativeFieldInfoPtr_field_Private_ExceptionDispatchInfo_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000134 RID: 308
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04000135 RID: 309
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ExceptionDispatchInfo_0;

		// Token: 0x04000136 RID: 310
		private static readonly IntPtr NativeMethodInfoPtr_get_UserResult_Public_get_Int32_0;

		// Token: 0x04000137 RID: 311
		private static readonly IntPtr NativeMethodInfoPtr_get_Error_Public_get_ExceptionDispatchInfo_0;

		// Token: 0x04000138 RID: 312
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04000139 RID: 313
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ExceptionDispatchInfo_0;
	}
}
