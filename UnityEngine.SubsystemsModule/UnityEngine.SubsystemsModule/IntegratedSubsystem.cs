using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000002 RID: 2
	public class IntegratedSubsystem : Object
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1182728, XrefRangeEnd = 1182730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetHandle(IntegratedSubsystem subsystem)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(subsystem);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntegratedSubsystem.NativeMethodInfoPtr_SetHandle_Internal_Void_IntegratedSubsystem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000002 RID: 2 RVA: 0x000020AC File Offset: 0x000002AC
		public unsafe virtual bool running
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1182733, RefRangeEnd = 1182734, XrefRangeStart = 1182730, XrefRangeEnd = 1182733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntegratedSubsystem.NativeMethodInfoPtr_get_running_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000003 RID: 3 RVA: 0x000020FC File Offset: 0x000002FC
		public unsafe bool valid
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1182734, XrefRangeEnd = 1182737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntegratedSubsystem.NativeMethodInfoPtr_get_valid_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000214C File Offset: 0x0000034C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1182737, XrefRangeEnd = 1182739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsRunning()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntegratedSubsystem.NativeMethodInfoPtr_IsRunning_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000219C File Offset: 0x0000039C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IntegratedSubsystem()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IntegratedSubsystem>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntegratedSubsystem.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000021E8 File Offset: 0x000003E8
		// Note: this type is marked as 'beforefieldinit'.
		static IntegratedSubsystem()
		{
			Il2CppClassPointerStore<IntegratedSubsystem>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.SubsystemsModule.dll", "UnityEngine", "IntegratedSubsystem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IntegratedSubsystem>.NativeClassPtr);
			IntegratedSubsystem.NativeFieldInfoPtr_m_Ptr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntegratedSubsystem>.NativeClassPtr, "m_Ptr");
			IntegratedSubsystem.NativeFieldInfoPtr_m_SubsystemDescriptor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntegratedSubsystem>.NativeClassPtr, "m_SubsystemDescriptor");
			IntegratedSubsystem.NativeMethodInfoPtr_SetHandle_Internal_Void_IntegratedSubsystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntegratedSubsystem>.NativeClassPtr, 100663297);
			IntegratedSubsystem.NativeMethodInfoPtr_get_running_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntegratedSubsystem>.NativeClassPtr, 100663298);
			IntegratedSubsystem.NativeMethodInfoPtr_get_valid_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntegratedSubsystem>.NativeClassPtr, 100663299);
			IntegratedSubsystem.NativeMethodInfoPtr_IsRunning_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntegratedSubsystem>.NativeClassPtr, 100663300);
			IntegratedSubsystem.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntegratedSubsystem>.NativeClassPtr, 100663301);
			IntegratedSubsystem.StartDelegateField = IL2CPP.ResolveICall<IntegratedSubsystem.StartDelegate>("UnityEngine.IntegratedSubsystem::Start");
			IntegratedSubsystem.StopDelegateField = IL2CPP.ResolveICall<IntegratedSubsystem.StopDelegate>("UnityEngine.IntegratedSubsystem::Stop");
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000022C2 File Offset: 0x000004C2
		public IntegratedSubsystem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000008 RID: 8 RVA: 0x000022CC File Offset: 0x000004CC
		// (set) Token: 0x06000009 RID: 9 RVA: 0x000022F4 File Offset: 0x000004F4
		public unsafe IntPtr m_Ptr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntegratedSubsystem.NativeFieldInfoPtr_m_Ptr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntegratedSubsystem.NativeFieldInfoPtr_m_Ptr)) = value;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000A RID: 10 RVA: 0x00002318 File Offset: 0x00000518
		// (set) Token: 0x0600000B RID: 11 RVA: 0x0000234C File Offset: 0x0000054C
		public unsafe ISubsystemDescriptor m_SubsystemDescriptor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntegratedSubsystem.NativeFieldInfoPtr_m_SubsystemDescriptor);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISubsystemDescriptor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntegratedSubsystem.NativeFieldInfoPtr_m_SubsystemDescriptor), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002371 File Offset: 0x00000571
		public void Start()
		{
			IntegratedSubsystem.StartDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002383 File Offset: 0x00000583
		public void Stop()
		{
			IntegratedSubsystem.StopDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002398 File Offset: 0x00000598
		public void Destroy()
		{
			IntPtr ptr = this.m_Ptr;
			SubsystemManager.RemoveIntegratedSubsystemByPtr(this.m_Ptr);
			SubsystemBindings.DestroySubsystem(ptr);
			this.m_Ptr = IntPtr.Zero;
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeFieldInfoPtr_m_Ptr;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeFieldInfoPtr_m_SubsystemDescriptor;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeMethodInfoPtr_SetHandle_Internal_Void_IntegratedSubsystem_0;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeMethodInfoPtr_get_running_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeMethodInfoPtr_get_valid_Internal_get_Boolean_0;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeMethodInfoPtr_IsRunning_Internal_Boolean_0;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000008 RID: 8
		private static readonly IntegratedSubsystem.StartDelegate StartDelegateField;

		// Token: 0x04000009 RID: 9
		private static readonly IntegratedSubsystem.StopDelegate StopDelegateField;

		// Token: 0x02000003 RID: 3
		// (Invoke) Token: 0x06000010 RID: 16
		private delegate void StartDelegate(IntPtr @this);

		// Token: 0x02000004 RID: 4
		// (Invoke) Token: 0x06000012 RID: 18
		private delegate void StopDelegate(IntPtr @this);
	}
}
