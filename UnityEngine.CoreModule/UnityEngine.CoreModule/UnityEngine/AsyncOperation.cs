using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000544 RID: 1348
	public class AsyncOperation : YieldInstruction
	{
		// Token: 0x06001C09 RID: 7177 RVA: 0x000585D0 File Offset: 0x000567D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 778454, XrefRangeEnd = 778456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InternalDestroy(IntPtr ptr)
		{
			checked
			{
				IntPtr* ptr2 = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncOperation.NativeMethodInfoPtr_InternalDestroy_Private_Static_Void_IntPtr_0, 0, (void**)ptr2, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06001C0A RID: 7178 RVA: 0x00058618 File Offset: 0x00056818
		public unsafe bool isDone
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 778458, RefRangeEnd = 778463, XrefRangeStart = 778456, XrefRangeEnd = 778458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncOperation.NativeMethodInfoPtr_get_isDone_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C0B RID: 7179 RVA: 0x00058668 File Offset: 0x00056868
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 778463, XrefRangeEnd = 778468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AsyncOperation.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C0C RID: 7180 RVA: 0x000586B8 File Offset: 0x000568B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 778468, XrefRangeEnd = 778469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvokeCompletionEvent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncOperation.NativeMethodInfoPtr_InvokeCompletionEvent_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C0D RID: 7181 RVA: 0x000586FC File Offset: 0x000568FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 778479, RefRangeEnd = 778480, XrefRangeStart = 778469, XrefRangeEnd = 778479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_completed(Action<AsyncOperation> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncOperation.NativeMethodInfoPtr_add_completed_Public_add_Void_Action_1_AsyncOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001C0E RID: 7182 RVA: 0x00058758 File Offset: 0x00056958
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 778480, XrefRangeEnd = 778490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_completed(Action<AsyncOperation> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncOperation.NativeMethodInfoPtr_remove_completed_Public_rem_Void_Action_1_AsyncOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001C0F RID: 7183 RVA: 0x000587B4 File Offset: 0x000569B4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AsyncOperation()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsyncOperation>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncOperation.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C10 RID: 7184 RVA: 0x00058800 File Offset: 0x00056A00
		// Note: this type is marked as 'beforefieldinit'.
		static AsyncOperation()
		{
			Il2CppClassPointerStore<AsyncOperation>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "AsyncOperation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsyncOperation>.NativeClassPtr);
			AsyncOperation.NativeFieldInfoPtr_m_Ptr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncOperation>.NativeClassPtr, "m_Ptr");
			AsyncOperation.NativeFieldInfoPtr_m_completeCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncOperation>.NativeClassPtr, "m_completeCallback");
			AsyncOperation.NativeMethodInfoPtr_InternalDestroy_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncOperation>.NativeClassPtr, 100665304);
			AsyncOperation.NativeMethodInfoPtr_get_isDone_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncOperation>.NativeClassPtr, 100665305);
			AsyncOperation.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncOperation>.NativeClassPtr, 100665306);
			AsyncOperation.NativeMethodInfoPtr_InvokeCompletionEvent_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncOperation>.NativeClassPtr, 100665307);
			AsyncOperation.NativeMethodInfoPtr_add_completed_Public_add_Void_Action_1_AsyncOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncOperation>.NativeClassPtr, 100665308);
			AsyncOperation.NativeMethodInfoPtr_remove_completed_Public_rem_Void_Action_1_AsyncOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncOperation>.NativeClassPtr, 100665309);
			AsyncOperation.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncOperation>.NativeClassPtr, 100665310);
			AsyncOperation.get_progressDelegateField = IL2CPP.ResolveICall<AsyncOperation.get_progressDelegate>("UnityEngine.AsyncOperation::get_progress");
			AsyncOperation.get_priorityDelegateField = IL2CPP.ResolveICall<AsyncOperation.get_priorityDelegate>("UnityEngine.AsyncOperation::get_priority");
			AsyncOperation.set_priorityDelegateField = IL2CPP.ResolveICall<AsyncOperation.set_priorityDelegate>("UnityEngine.AsyncOperation::set_priority");
			AsyncOperation.get_allowSceneActivationDelegateField = IL2CPP.ResolveICall<AsyncOperation.get_allowSceneActivationDelegate>("UnityEngine.AsyncOperation::get_allowSceneActivation");
			AsyncOperation.set_allowSceneActivationDelegateField = IL2CPP.ResolveICall<AsyncOperation.set_allowSceneActivationDelegate>("UnityEngine.AsyncOperation::set_allowSceneActivation");
		}

		// Token: 0x06001C11 RID: 7185 RVA: 0x0005892F File Offset: 0x00056B2F
		public AsyncOperation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06001C12 RID: 7186 RVA: 0x00058938 File Offset: 0x00056B38
		// (set) Token: 0x06001C13 RID: 7187 RVA: 0x00058960 File Offset: 0x00056B60
		public unsafe IntPtr m_Ptr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncOperation.NativeFieldInfoPtr_m_Ptr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncOperation.NativeFieldInfoPtr_m_Ptr)) = value;
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06001C14 RID: 7188 RVA: 0x00058984 File Offset: 0x00056B84
		// (set) Token: 0x06001C15 RID: 7189 RVA: 0x000589B8 File Offset: 0x00056BB8
		public unsafe Action<AsyncOperation> m_completeCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncOperation.NativeFieldInfoPtr_m_completeCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<AsyncOperation>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncOperation.NativeFieldInfoPtr_m_completeCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06001C16 RID: 7190 RVA: 0x000589DD File Offset: 0x00056BDD
		public float progress
		{
			get
			{
				return AsyncOperation.get_progressDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06001C17 RID: 7191 RVA: 0x000589EF File Offset: 0x00056BEF
		// (set) Token: 0x06001C18 RID: 7192 RVA: 0x00058A01 File Offset: 0x00056C01
		public int priority
		{
			get
			{
				return AsyncOperation.get_priorityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AsyncOperation.set_priorityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06001C19 RID: 7193 RVA: 0x00058A17 File Offset: 0x00056C17
		// (set) Token: 0x06001C1A RID: 7194 RVA: 0x00058A29 File Offset: 0x00056C29
		public bool allowSceneActivation
		{
			get
			{
				return AsyncOperation.get_allowSceneActivationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AsyncOperation.set_allowSceneActivationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x0400119D RID: 4509
		private static readonly IntPtr NativeFieldInfoPtr_m_Ptr;

		// Token: 0x0400119E RID: 4510
		private static readonly IntPtr NativeFieldInfoPtr_m_completeCallback;

		// Token: 0x0400119F RID: 4511
		private static readonly IntPtr NativeMethodInfoPtr_InternalDestroy_Private_Static_Void_IntPtr_0;

		// Token: 0x040011A0 RID: 4512
		private static readonly IntPtr NativeMethodInfoPtr_get_isDone_Public_get_Boolean_0;

		// Token: 0x040011A1 RID: 4513
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x040011A2 RID: 4514
		private static readonly IntPtr NativeMethodInfoPtr_InvokeCompletionEvent_Internal_Void_0;

		// Token: 0x040011A3 RID: 4515
		private static readonly IntPtr NativeMethodInfoPtr_add_completed_Public_add_Void_Action_1_AsyncOperation_0;

		// Token: 0x040011A4 RID: 4516
		private static readonly IntPtr NativeMethodInfoPtr_remove_completed_Public_rem_Void_Action_1_AsyncOperation_0;

		// Token: 0x040011A5 RID: 4517
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040011A6 RID: 4518
		private static readonly AsyncOperation.get_progressDelegate get_progressDelegateField;

		// Token: 0x040011A7 RID: 4519
		private static readonly AsyncOperation.get_priorityDelegate get_priorityDelegateField;

		// Token: 0x040011A8 RID: 4520
		private static readonly AsyncOperation.set_priorityDelegate set_priorityDelegateField;

		// Token: 0x040011A9 RID: 4521
		private static readonly AsyncOperation.get_allowSceneActivationDelegate get_allowSceneActivationDelegateField;

		// Token: 0x040011AA RID: 4522
		private static readonly AsyncOperation.set_allowSceneActivationDelegate set_allowSceneActivationDelegateField;

		// Token: 0x02000545 RID: 1349
		// (Invoke) Token: 0x06001C1C RID: 7196
		private delegate float get_progressDelegate(IntPtr @this);

		// Token: 0x02000546 RID: 1350
		// (Invoke) Token: 0x06001C1E RID: 7198
		private delegate int get_priorityDelegate(IntPtr @this);

		// Token: 0x02000547 RID: 1351
		// (Invoke) Token: 0x06001C20 RID: 7200
		private delegate void set_priorityDelegate(IntPtr @this, int value);

		// Token: 0x02000548 RID: 1352
		// (Invoke) Token: 0x06001C22 RID: 7202
		private delegate bool get_allowSceneActivationDelegate(IntPtr @this);

		// Token: 0x02000549 RID: 1353
		// (Invoke) Token: 0x06001C24 RID: 7204
		private delegate void set_allowSceneActivationDelegate(IntPtr @this, bool value);
	}
}
