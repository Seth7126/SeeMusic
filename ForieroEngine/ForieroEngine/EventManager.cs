using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using UnityEngine;

namespace ForieroEngine
{
	// Token: 0x02000048 RID: 72
	public class EventManager : MonoBehaviour
	{
		// Token: 0x06000327 RID: 807 RVA: 0x0000EE2C File Offset: 0x0000D02C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115972, XrefRangeEnd = 1115986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Init()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventManager.NativeMethodInfoPtr_Init_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000328 RID: 808 RVA: 0x0000EE60 File Offset: 0x0000D060
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115986, XrefRangeEnd = 1116031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EventManager.EventDelegate AddDelegate<T>(EventManager.EventDelegate<T> del)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(del);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventManager.MethodInfoStoreGeneric_AddDelegate_Private_Static_EventDelegate_EventDelegate_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventManager.EventDelegate>(intPtr3) : null;
			}
		}

		// Token: 0x06000329 RID: 809 RVA: 0x0000EEC0 File Offset: 0x0000D0C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116031, XrefRangeEnd = 1116037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddListener<T>(EventManager.EventDelegate<T> del)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(del);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventManager.MethodInfoStoreGeneric_AddListener_Public_Static_Void_EventDelegate_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600032A RID: 810 RVA: 0x0000EF0C File Offset: 0x0000D10C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116037, XrefRangeEnd = 1116046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddListenerOnce<T>(EventManager.EventDelegate<T> del)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(del);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventManager.MethodInfoStoreGeneric_AddListenerOnce_Public_Void_EventDelegate_1_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600032B RID: 811 RVA: 0x0000EF68 File Offset: 0x0000D168
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116046, XrefRangeEnd = 1116082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveListener<T>(EventManager.EventDelegate<T> del)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(del);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventManager.MethodInfoStoreGeneric_RemoveListener_Public_Static_Void_EventDelegate_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600032C RID: 812 RVA: 0x0000EFB4 File Offset: 0x0000D1B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116082, XrefRangeEnd = 1116098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveAll()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventManager.NativeMethodInfoPtr_RemoveAll_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0000EFE8 File Offset: 0x0000D1E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116098, XrefRangeEnd = 1116106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasListener<T>(EventManager.EventDelegate<T> del)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(del);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventManager.MethodInfoStoreGeneric_HasListener_Public_Static_Boolean_EventDelegate_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600032E RID: 814 RVA: 0x0000F040 File Offset: 0x0000D240
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1116165, RefRangeEnd = 1116167, XrefRangeStart = 1116106, XrefRangeEnd = 1116165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TriggerEvent(EventManager.IEMEvent e)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventManager.NativeMethodInfoPtr_TriggerEvent_Public_Static_Void_IEMEvent_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600032F RID: 815 RVA: 0x0000F08C File Offset: 0x0000D28C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116167, XrefRangeEnd = 1116178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool QueueEvent(EventManager.IEMEvent evt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventManager.NativeMethodInfoPtr_QueueEvent_Public_Static_Boolean_IEMEvent_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0000F0E4 File Offset: 0x0000D2E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116178, XrefRangeEnd = 1116199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventManager.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000331 RID: 817 RVA: 0x0000F128 File Offset: 0x0000D328
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116199, XrefRangeEnd = 1116219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnApplicationQuit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventManager.NativeMethodInfoPtr_OnApplicationQuit_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000332 RID: 818 RVA: 0x0000F16C File Offset: 0x0000D36C
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventManager()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventManager>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventManager.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0000F1B8 File Offset: 0x0000D3B8
		// Note: this type is marked as 'beforefieldinit'.
		static EventManager()
		{
			Il2CppClassPointerStore<EventManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "ForieroEngine", "EventManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventManager>.NativeClassPtr);
			EventManager.NativeFieldInfoPtr_limitQueueProcesing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventManager>.NativeClassPtr, "limitQueueProcesing");
			EventManager.NativeFieldInfoPtr_queueProcessTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventManager>.NativeClassPtr, "queueProcessTime");
			EventManager.NativeFieldInfoPtr_m_eventQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventManager>.NativeClassPtr, "m_eventQueue");
			EventManager.NativeFieldInfoPtr_delegates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventManager>.NativeClassPtr, "delegates");
			EventManager.NativeFieldInfoPtr_delegateLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventManager>.NativeClassPtr, "delegateLookup");
			EventManager.NativeFieldInfoPtr_onceLookups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventManager>.NativeClassPtr, "onceLookups");
			EventManager.NativeFieldInfoPtr_evt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventManager>.NativeClassPtr, "evt");
			EventManager.NativeMethodInfoPtr_Init_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventManager>.NativeClassPtr, 100663599);
			EventManager.NativeMethodInfoPtr_AddDelegate_Private_Static_EventDelegate_EventDelegate_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventManager>.NativeClassPtr, 100663600);
			EventManager.NativeMethodInfoPtr_AddListener_Public_Static_Void_EventDelegate_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventManager>.NativeClassPtr, 100663601);
			EventManager.NativeMethodInfoPtr_AddListenerOnce_Public_Void_EventDelegate_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventManager>.NativeClassPtr, 100663602);
			EventManager.NativeMethodInfoPtr_RemoveListener_Public_Static_Void_EventDelegate_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventManager>.NativeClassPtr, 100663603);
			EventManager.NativeMethodInfoPtr_RemoveAll_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventManager>.NativeClassPtr, 100663604);
			EventManager.NativeMethodInfoPtr_HasListener_Public_Static_Boolean_EventDelegate_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventManager>.NativeClassPtr, 100663605);
			EventManager.NativeMethodInfoPtr_TriggerEvent_Public_Static_Void_IEMEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventManager>.NativeClassPtr, 100663606);
			EventManager.NativeMethodInfoPtr_QueueEvent_Public_Static_Boolean_IEMEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventManager>.NativeClassPtr, 100663607);
			EventManager.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventManager>.NativeClassPtr, 100663608);
			EventManager.NativeMethodInfoPtr_OnApplicationQuit_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventManager>.NativeClassPtr, 100663609);
			EventManager.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventManager>.NativeClassPtr, 100663610);
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00002C74 File Offset: 0x00000E74
		public EventManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000335 RID: 821 RVA: 0x0000F364 File Offset: 0x0000D564
		// (set) Token: 0x06000336 RID: 822 RVA: 0x0000F382 File Offset: 0x0000D582
		public unsafe static bool limitQueueProcesing
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(EventManager.NativeFieldInfoPtr_limitQueueProcesing, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EventManager.NativeFieldInfoPtr_limitQueueProcesing, (void*)(&value));
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000337 RID: 823 RVA: 0x0000F394 File Offset: 0x0000D594
		// (set) Token: 0x06000338 RID: 824 RVA: 0x0000F3B2 File Offset: 0x0000D5B2
		public unsafe static float queueProcessTime
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(EventManager.NativeFieldInfoPtr_queueProcessTime, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EventManager.NativeFieldInfoPtr_queueProcessTime, (void*)(&value));
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000339 RID: 825 RVA: 0x0000F3C4 File Offset: 0x0000D5C4
		// (set) Token: 0x0600033A RID: 826 RVA: 0x0000F3EF File Offset: 0x0000D5EF
		public unsafe static Queue m_eventQueue
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EventManager.NativeFieldInfoPtr_m_eventQueue, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Queue>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EventManager.NativeFieldInfoPtr_m_eventQueue, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600033B RID: 827 RVA: 0x0000F404 File Offset: 0x0000D604
		// (set) Token: 0x0600033C RID: 828 RVA: 0x0000F42F File Offset: 0x0000D62F
		public unsafe static Dictionary<Type, EventManager.EventDelegate> delegates
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EventManager.NativeFieldInfoPtr_delegates, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Type, EventManager.EventDelegate>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EventManager.NativeFieldInfoPtr_delegates, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600033D RID: 829 RVA: 0x0000F444 File Offset: 0x0000D644
		// (set) Token: 0x0600033E RID: 830 RVA: 0x0000F46F File Offset: 0x0000D66F
		public unsafe static Dictionary<Delegate, EventManager.EventDelegate> delegateLookup
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EventManager.NativeFieldInfoPtr_delegateLookup, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Delegate, EventManager.EventDelegate>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EventManager.NativeFieldInfoPtr_delegateLookup, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600033F RID: 831 RVA: 0x0000F484 File Offset: 0x0000D684
		// (set) Token: 0x06000340 RID: 832 RVA: 0x0000F4AF File Offset: 0x0000D6AF
		public unsafe static Dictionary<Delegate, Delegate> onceLookups
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EventManager.NativeFieldInfoPtr_onceLookups, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Delegate, Delegate>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EventManager.NativeFieldInfoPtr_onceLookups, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000341 RID: 833 RVA: 0x0000F4C4 File Offset: 0x0000D6C4
		// (set) Token: 0x06000342 RID: 834 RVA: 0x0000F4F8 File Offset: 0x0000D6F8
		public unsafe EventManager.IEMEvent evt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventManager.NativeFieldInfoPtr_evt);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventManager.IEMEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventManager.NativeFieldInfoPtr_evt), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000216 RID: 534
		private static readonly IntPtr NativeFieldInfoPtr_limitQueueProcesing;

		// Token: 0x04000217 RID: 535
		private static readonly IntPtr NativeFieldInfoPtr_queueProcessTime;

		// Token: 0x04000218 RID: 536
		private static readonly IntPtr NativeFieldInfoPtr_m_eventQueue;

		// Token: 0x04000219 RID: 537
		private static readonly IntPtr NativeFieldInfoPtr_delegates;

		// Token: 0x0400021A RID: 538
		private static readonly IntPtr NativeFieldInfoPtr_delegateLookup;

		// Token: 0x0400021B RID: 539
		private static readonly IntPtr NativeFieldInfoPtr_onceLookups;

		// Token: 0x0400021C RID: 540
		private static readonly IntPtr NativeFieldInfoPtr_evt;

		// Token: 0x0400021D RID: 541
		private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Static_Void_0;

		// Token: 0x0400021E RID: 542
		private static readonly IntPtr NativeMethodInfoPtr_AddDelegate_Private_Static_EventDelegate_EventDelegate_1_T_0;

		// Token: 0x0400021F RID: 543
		private static readonly IntPtr NativeMethodInfoPtr_AddListener_Public_Static_Void_EventDelegate_1_T_0;

		// Token: 0x04000220 RID: 544
		private static readonly IntPtr NativeMethodInfoPtr_AddListenerOnce_Public_Void_EventDelegate_1_T_0;

		// Token: 0x04000221 RID: 545
		private static readonly IntPtr NativeMethodInfoPtr_RemoveListener_Public_Static_Void_EventDelegate_1_T_0;

		// Token: 0x04000222 RID: 546
		private static readonly IntPtr NativeMethodInfoPtr_RemoveAll_Public_Static_Void_0;

		// Token: 0x04000223 RID: 547
		private static readonly IntPtr NativeMethodInfoPtr_HasListener_Public_Static_Boolean_EventDelegate_1_T_0;

		// Token: 0x04000224 RID: 548
		private static readonly IntPtr NativeMethodInfoPtr_TriggerEvent_Public_Static_Void_IEMEvent_0;

		// Token: 0x04000225 RID: 549
		private static readonly IntPtr NativeMethodInfoPtr_QueueEvent_Public_Static_Boolean_IEMEvent_0;

		// Token: 0x04000226 RID: 550
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x04000227 RID: 551
		private static readonly IntPtr NativeMethodInfoPtr_OnApplicationQuit_Public_Void_0;

		// Token: 0x04000228 RID: 552
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000049 RID: 73
		[StructLayout(2)]
		public struct Test
		{
			// Token: 0x06000343 RID: 835 RVA: 0x0000F51D File Offset: 0x0000D71D
			// Note: this type is marked as 'beforefieldinit'.
			static Test()
			{
				Il2CppClassPointerStore<EventManager.Test>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EventManager>.NativeClassPtr, "Test");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventManager.Test>.NativeClassPtr);
				EventManager.Test.NativeFieldInfoPtr_i = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventManager.Test>.NativeClassPtr, "i");
			}

			// Token: 0x06000344 RID: 836 RVA: 0x0000F551 File Offset: 0x0000D751
			public global::Il2CppSystem.Object BoxIl2CppObject()
			{
				return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EventManager.Test>.NativeClassPtr, ref this));
			}

			// Token: 0x04000229 RID: 553
			private static readonly IntPtr NativeFieldInfoPtr_i;

			// Token: 0x0400022A RID: 554
			[FieldOffset(0)]
			public int i;
		}

		// Token: 0x0200004A RID: 74
		public class IEMEvent : Il2CppObjectBase
		{
			// Token: 0x06000345 RID: 837 RVA: 0x0000F563 File Offset: 0x0000D763
			// Note: this type is marked as 'beforefieldinit'.
			static IEMEvent()
			{
				Il2CppClassPointerStore<EventManager.IEMEvent>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EventManager>.NativeClassPtr, "IEMEvent");
			}

			// Token: 0x06000346 RID: 838 RVA: 0x0000BB70 File Offset: 0x00009D70
			public IEMEvent(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x0200004B RID: 75
		public sealed class EventDelegate<T> : MulticastDelegate
		{
			// Token: 0x06000347 RID: 839 RVA: 0x0000F57C File Offset: 0x0000D77C
			[CallerCount(211)]
			[CachedScanResults(RefRangeStart = 517554, RefRangeEnd = 517765, XrefRangeStart = 517554, XrefRangeEnd = 517765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EventDelegate(global::Il2CppSystem.Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventManager.EventDelegate<T>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventManager.EventDelegate<T>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000348 RID: 840 RVA: 0x0000F5F4 File Offset: 0x0000D7F4
			[CallerCount(0)]
			public unsafe void Invoke(T e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = e;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref e;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(EventManager.EventDelegate<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				}
			}

			// Token: 0x06000349 RID: 841 RVA: 0x0000F68C File Offset: 0x0000D88C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 20733, RefRangeEnd = 20734, XrefRangeStart = 20733, XrefRangeEnd = 20734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(T e, AsyncCallback callback, global::Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = e;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref e;
					}
					ptr2 = intPtr;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(EventManager.EventDelegate<T>.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_T_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr2;
				return (intPtr4 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr4) : null;
			}

			// Token: 0x0600034A RID: 842 RVA: 0x0000F768 File Offset: 0x0000D968
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventManager.EventDelegate<T>.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600034B RID: 843 RVA: 0x0000F7C4 File Offset: 0x0000D9C4
			// Note: this type is marked as 'beforefieldinit'.
			static EventDelegate()
			{
				Il2CppClassPointerStore<EventManager.EventDelegate<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EventManager>.NativeClassPtr, "EventDelegate`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				EventManager.EventDelegate<T>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventManager.EventDelegate<T>>.NativeClassPtr, 100663612);
				EventManager.EventDelegate<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventManager.EventDelegate<T>>.NativeClassPtr, 100663613);
				EventManager.EventDelegate<T>.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_T_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventManager.EventDelegate<T>>.NativeClassPtr, 100663614);
				EventManager.EventDelegate<T>.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventManager.EventDelegate<T>>.NativeClassPtr, 100663615);
			}

			// Token: 0x0600034C RID: 844 RVA: 0x0000A399 File Offset: 0x00008599
			public EventDelegate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600034D RID: 845 RVA: 0x0000F870 File Offset: 0x0000DA70
			public static implicit operator EventManager.EventDelegate<T>(Action<T> A_0)
			{
				return DelegateSupport.ConvertDelegate<EventManager.EventDelegate<T>>(A_0);
			}

			// Token: 0x0600034E RID: 846 RVA: 0x0000F878 File Offset: 0x0000DA78
			public static EventManager.EventDelegate<T>operator +(EventManager.EventDelegate<T> A_0, EventManager.EventDelegate<T> A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<EventManager.EventDelegate<T>>();
			}

			// Token: 0x0600034F RID: 847 RVA: 0x0000F886 File Offset: 0x0000DA86
			public static EventManager.EventDelegate<T>operator -(EventManager.EventDelegate<T> A_0, EventManager.EventDelegate<T> A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<EventManager.EventDelegate<T>>();
				}
				return delegate2;
			}

			// Token: 0x0400022B RID: 555
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400022C RID: 556
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_T_0;

			// Token: 0x0400022D RID: 557
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_T_AsyncCallback_Object_0;

			// Token: 0x0400022E RID: 558
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x0200004C RID: 76
		public sealed class EventDelegate : MulticastDelegate
		{
			// Token: 0x06000350 RID: 848 RVA: 0x0000F898 File Offset: 0x0000DA98
			[CallerCount(211)]
			[CachedScanResults(RefRangeStart = 517554, RefRangeEnd = 517765, XrefRangeStart = 517554, XrefRangeEnd = 517765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EventDelegate(global::Il2CppSystem.Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventManager.EventDelegate>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventManager.EventDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000351 RID: 849 RVA: 0x0000F910 File Offset: 0x0000DB10
			[CallerCount(0)]
			public unsafe void Invoke(EventManager.IEMEvent e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventManager.EventDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IEMEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000352 RID: 850 RVA: 0x0000F96C File Offset: 0x0000DB6C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 20733, RefRangeEnd = 20734, XrefRangeStart = 20733, XrefRangeEnd = 20734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(EventManager.IEMEvent e, AsyncCallback callback, global::Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventManager.EventDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IEMEvent_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06000353 RID: 851 RVA: 0x0000FA0C File Offset: 0x0000DC0C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventManager.EventDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000354 RID: 852 RVA: 0x0000FA68 File Offset: 0x0000DC68
			// Note: this type is marked as 'beforefieldinit'.
			static EventDelegate()
			{
				Il2CppClassPointerStore<EventManager.EventDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EventManager>.NativeClassPtr, "EventDelegate");
				EventManager.EventDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventManager.EventDelegate>.NativeClassPtr, 100663616);
				EventManager.EventDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IEMEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventManager.EventDelegate>.NativeClassPtr, 100663617);
				EventManager.EventDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IEMEvent_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventManager.EventDelegate>.NativeClassPtr, 100663618);
				EventManager.EventDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventManager.EventDelegate>.NativeClassPtr, 100663619);
			}

			// Token: 0x06000355 RID: 853 RVA: 0x0000A399 File Offset: 0x00008599
			public EventDelegate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000356 RID: 854 RVA: 0x0000FAD9 File Offset: 0x0000DCD9
			public static implicit operator EventManager.EventDelegate(Action<EventManager.IEMEvent> A_0)
			{
				return DelegateSupport.ConvertDelegate<EventManager.EventDelegate>(A_0);
			}

			// Token: 0x06000357 RID: 855 RVA: 0x0000FAE1 File Offset: 0x0000DCE1
			public static EventManager.EventDelegate operator +(EventManager.EventDelegate A_0, EventManager.EventDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<EventManager.EventDelegate>();
			}

			// Token: 0x06000358 RID: 856 RVA: 0x0000FAEF File Offset: 0x0000DCEF
			public static EventManager.EventDelegate operator -(EventManager.EventDelegate A_0, EventManager.EventDelegate A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<EventManager.EventDelegate>();
				}
				return delegate2;
			}

			// Token: 0x0400022F RID: 559
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000230 RID: 560
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IEMEvent_0;

			// Token: 0x04000231 RID: 561
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IEMEvent_AsyncCallback_Object_0;

			// Token: 0x04000232 RID: 562
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x0200004D RID: 77
		[ObfuscatedName("ForieroEngine.EventManager/<>c__DisplayClass11_0`1")]
		public sealed class __c__DisplayClass11_0<T> : global::Il2CppSystem.Object
		{
			// Token: 0x06000359 RID: 857 RVA: 0x0000FB00 File Offset: 0x0000DD00
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass11_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventManager.__c__DisplayClass11_0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventManager.__c__DisplayClass11_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600035A RID: 858 RVA: 0x0000FB4C File Offset: 0x0000DD4C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115967, XrefRangeEnd = 1115972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AddDelegate_b__0(EventManager.IEMEvent e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventManager.__c__DisplayClass11_0<T>.NativeMethodInfoPtr__AddDelegate_b__0_Internal_Void_IEMEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600035B RID: 859 RVA: 0x0000FBA8 File Offset: 0x0000DDA8
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass11_0()
			{
				Il2CppClassPointerStore<EventManager.__c__DisplayClass11_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EventManager>.NativeClassPtr, "<>c__DisplayClass11_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventManager.__c__DisplayClass11_0<T>>.NativeClassPtr);
				EventManager.__c__DisplayClass11_0<T>.NativeFieldInfoPtr_del = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventManager.__c__DisplayClass11_0<T>>.NativeClassPtr, "del");
				EventManager.__c__DisplayClass11_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventManager.__c__DisplayClass11_0<T>>.NativeClassPtr, 100663620);
				EventManager.__c__DisplayClass11_0<T>.NativeMethodInfoPtr__AddDelegate_b__0_Internal_Void_IEMEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventManager.__c__DisplayClass11_0<T>>.NativeClassPtr, 100663621);
			}

			// Token: 0x0600035C RID: 860 RVA: 0x00004557 File Offset: 0x00002757
			public __c__DisplayClass11_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000F7 RID: 247
			// (get) Token: 0x0600035D RID: 861 RVA: 0x0000FC4C File Offset: 0x0000DE4C
			// (set) Token: 0x0600035E RID: 862 RVA: 0x0000FC80 File Offset: 0x0000DE80
			public unsafe EventManager.EventDelegate<T> del
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventManager.__c__DisplayClass11_0<T>.NativeFieldInfoPtr_del);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventManager.EventDelegate<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventManager.__c__DisplayClass11_0<T>.NativeFieldInfoPtr_del), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000233 RID: 563
			private static readonly IntPtr NativeFieldInfoPtr_del;

			// Token: 0x04000234 RID: 564
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000235 RID: 565
			private static readonly IntPtr NativeMethodInfoPtr__AddDelegate_b__0_Internal_Void_IEMEvent_0;
		}

		// Token: 0x0200004E RID: 78
		private sealed class MethodInfoStoreGeneric_AddDelegate_Private_Static_EventDelegate_EventDelegate_1_T_0<T>
		{
			// Token: 0x04000236 RID: 566
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EventManager.NativeMethodInfoPtr_AddDelegate_Private_Static_EventDelegate_EventDelegate_1_T_0, Il2CppClassPointerStore<EventManager>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200004F RID: 79
		private sealed class MethodInfoStoreGeneric_AddListener_Public_Static_Void_EventDelegate_1_T_0<T>
		{
			// Token: 0x04000237 RID: 567
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EventManager.NativeMethodInfoPtr_AddListener_Public_Static_Void_EventDelegate_1_T_0, Il2CppClassPointerStore<EventManager>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000050 RID: 80
		private sealed class MethodInfoStoreGeneric_AddListenerOnce_Public_Void_EventDelegate_1_T_0<T>
		{
			// Token: 0x04000238 RID: 568
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EventManager.NativeMethodInfoPtr_AddListenerOnce_Public_Void_EventDelegate_1_T_0, Il2CppClassPointerStore<EventManager>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000051 RID: 81
		private sealed class MethodInfoStoreGeneric_RemoveListener_Public_Static_Void_EventDelegate_1_T_0<T>
		{
			// Token: 0x04000239 RID: 569
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EventManager.NativeMethodInfoPtr_RemoveListener_Public_Static_Void_EventDelegate_1_T_0, Il2CppClassPointerStore<EventManager>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000052 RID: 82
		private sealed class MethodInfoStoreGeneric_HasListener_Public_Static_Boolean_EventDelegate_1_T_0<T>
		{
			// Token: 0x0400023A RID: 570
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EventManager.NativeMethodInfoPtr_HasListener_Public_Static_Boolean_EventDelegate_1_T_0, Il2CppClassPointerStore<EventManager>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
