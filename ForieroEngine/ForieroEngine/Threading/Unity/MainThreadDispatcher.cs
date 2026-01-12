using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace ForieroEngine.Threading.Unity
{
	// Token: 0x020000AB RID: 171
	public class MainThreadDispatcher : MonoBehaviour
	{
		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x00017BC0 File Offset: 0x00015DC0
		public unsafe static MainThreadDispatcher Instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116595, XrefRangeEnd = 1116609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MainThreadDispatcher.NativeMethodInfoPtr_get_Instance_Public_Static_get_MainThreadDispatcher_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MainThreadDispatcher>(intPtr3) : null;
			}
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x00017C08 File Offset: 0x00015E08
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1116633, RefRangeEnd = 1116636, XrefRangeStart = 1116609, XrefRangeEnd = 1116633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MainThreadDispatcher.NativeMethodInfoPtr_Create_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00017C3C File Offset: 0x00015E3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116636, XrefRangeEnd = 1116657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MainThreadDispatcher.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x00017C80 File Offset: 0x00015E80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116657, XrefRangeEnd = 1116661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Execute(Action action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MainThreadDispatcher.NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00017CDC File Offset: 0x00015EDC
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1116723, RefRangeEnd = 1116734, XrefRangeStart = 1116661, XrefRangeEnd = 1116723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Run(Action action, MainThreadDispatcher.UpdateType updateType = MainThreadDispatcher.UpdateType.FixedUpdate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref updateType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MainThreadDispatcher.NativeMethodInfoPtr_Run_Public_Static_Void_Action_UpdateType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x00017D3C File Offset: 0x00015F3C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1116784, RefRangeEnd = 1116787, XrefRangeStart = 1116734, XrefRangeEnd = 1116784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleActions(MainThreadDispatcher.UpdateType updateType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref updateType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MainThreadDispatcher.NativeMethodInfoPtr_HandleActions_Private_Void_UpdateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x00017D90 File Offset: 0x00015F90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116787, XrefRangeEnd = 1116794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FixedUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MainThreadDispatcher.NativeMethodInfoPtr_FixedUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x00017DD4 File Offset: 0x00015FD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116794, XrefRangeEnd = 1116801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MainThreadDispatcher.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00017E18 File Offset: 0x00016018
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116801, XrefRangeEnd = 1116808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LateUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MainThreadDispatcher.NativeMethodInfoPtr_LateUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00017E5C File Offset: 0x0001605C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1116809, RefRangeEnd = 1116810, XrefRangeStart = 1116808, XrefRangeEnd = 1116809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThreadSleep(int length)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref length;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MainThreadDispatcher.NativeMethodInfoPtr_ThreadSleep_Public_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x00017EA4 File Offset: 0x000160A4
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MainThreadDispatcher()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MainThreadDispatcher>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MainThreadDispatcher.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x00017EF0 File Offset: 0x000160F0
		// Note: this type is marked as 'beforefieldinit'.
		static MainThreadDispatcher()
		{
			Il2CppClassPointerStore<MainThreadDispatcher>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "ForieroEngine.Threading.Unity", "MainThreadDispatcher");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MainThreadDispatcher>.NativeClassPtr);
			MainThreadDispatcher.NativeFieldInfoPtr_unityFixedUpdate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainThreadDispatcher>.NativeClassPtr, "unityFixedUpdate");
			MainThreadDispatcher.NativeFieldInfoPtr_unityUpdate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainThreadDispatcher>.NativeClassPtr, "unityUpdate");
			MainThreadDispatcher.NativeFieldInfoPtr_unityLateUpdate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainThreadDispatcher>.NativeClassPtr, "unityLateUpdate");
			MainThreadDispatcher.NativeFieldInfoPtr__instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainThreadDispatcher>.NativeClassPtr, "_instance");
			MainThreadDispatcher.NativeFieldInfoPtr_actionQueueDict = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainThreadDispatcher>.NativeClassPtr, "actionQueueDict");
			MainThreadDispatcher.NativeFieldInfoPtr_actionRunnerDict = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MainThreadDispatcher>.NativeClassPtr, "actionRunnerDict");
			MainThreadDispatcher.NativeMethodInfoPtr_get_Instance_Public_Static_get_MainThreadDispatcher_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainThreadDispatcher>.NativeClassPtr, 100663774);
			MainThreadDispatcher.NativeMethodInfoPtr_Create_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainThreadDispatcher>.NativeClassPtr, 100663775);
			MainThreadDispatcher.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainThreadDispatcher>.NativeClassPtr, 100663776);
			MainThreadDispatcher.NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainThreadDispatcher>.NativeClassPtr, 100663777);
			MainThreadDispatcher.NativeMethodInfoPtr_Run_Public_Static_Void_Action_UpdateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainThreadDispatcher>.NativeClassPtr, 100663778);
			MainThreadDispatcher.NativeMethodInfoPtr_HandleActions_Private_Void_UpdateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainThreadDispatcher>.NativeClassPtr, 100663779);
			MainThreadDispatcher.NativeMethodInfoPtr_FixedUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainThreadDispatcher>.NativeClassPtr, 100663780);
			MainThreadDispatcher.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainThreadDispatcher>.NativeClassPtr, 100663781);
			MainThreadDispatcher.NativeMethodInfoPtr_LateUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainThreadDispatcher>.NativeClassPtr, 100663782);
			MainThreadDispatcher.NativeMethodInfoPtr_ThreadSleep_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainThreadDispatcher>.NativeClassPtr, 100663783);
			MainThreadDispatcher.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainThreadDispatcher>.NativeClassPtr, 100663784);
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x00002C74 File Offset: 0x00000E74
		public MainThreadDispatcher(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x00018074 File Offset: 0x00016274
		// (set) Token: 0x060004F1 RID: 1265 RVA: 0x0001809F File Offset: 0x0001629F
		public unsafe static MainThreadDispatcher.UpdateEvent unityFixedUpdate
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MainThreadDispatcher.NativeFieldInfoPtr_unityFixedUpdate, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MainThreadDispatcher.UpdateEvent>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MainThreadDispatcher.NativeFieldInfoPtr_unityFixedUpdate, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x000180B4 File Offset: 0x000162B4
		// (set) Token: 0x060004F3 RID: 1267 RVA: 0x000180DF File Offset: 0x000162DF
		public unsafe static MainThreadDispatcher.UpdateEvent unityUpdate
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MainThreadDispatcher.NativeFieldInfoPtr_unityUpdate, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MainThreadDispatcher.UpdateEvent>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MainThreadDispatcher.NativeFieldInfoPtr_unityUpdate, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x000180F4 File Offset: 0x000162F4
		// (set) Token: 0x060004F5 RID: 1269 RVA: 0x0001811F File Offset: 0x0001631F
		public unsafe static MainThreadDispatcher.UpdateEvent unityLateUpdate
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MainThreadDispatcher.NativeFieldInfoPtr_unityLateUpdate, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MainThreadDispatcher.UpdateEvent>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MainThreadDispatcher.NativeFieldInfoPtr_unityLateUpdate, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x00018134 File Offset: 0x00016334
		// (set) Token: 0x060004F7 RID: 1271 RVA: 0x0001815F File Offset: 0x0001635F
		public unsafe static MainThreadDispatcher _instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MainThreadDispatcher.NativeFieldInfoPtr__instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MainThreadDispatcher>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MainThreadDispatcher.NativeFieldInfoPtr__instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060004F8 RID: 1272 RVA: 0x00018174 File Offset: 0x00016374
		// (set) Token: 0x060004F9 RID: 1273 RVA: 0x0001819F File Offset: 0x0001639F
		public unsafe static Dictionary<MainThreadDispatcher.UpdateType, Queue<Action>> actionQueueDict
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MainThreadDispatcher.NativeFieldInfoPtr_actionQueueDict, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<MainThreadDispatcher.UpdateType, Queue<Action>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MainThreadDispatcher.NativeFieldInfoPtr_actionQueueDict, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060004FA RID: 1274 RVA: 0x000181B4 File Offset: 0x000163B4
		// (set) Token: 0x060004FB RID: 1275 RVA: 0x000181DF File Offset: 0x000163DF
		public unsafe static Dictionary<MainThreadDispatcher.UpdateType, Queue<Action>> actionRunnerDict
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MainThreadDispatcher.NativeFieldInfoPtr_actionRunnerDict, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<MainThreadDispatcher.UpdateType, Queue<Action>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MainThreadDispatcher.NativeFieldInfoPtr_actionRunnerDict, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400034D RID: 845
		private static readonly IntPtr NativeFieldInfoPtr_unityFixedUpdate;

		// Token: 0x0400034E RID: 846
		private static readonly IntPtr NativeFieldInfoPtr_unityUpdate;

		// Token: 0x0400034F RID: 847
		private static readonly IntPtr NativeFieldInfoPtr_unityLateUpdate;

		// Token: 0x04000350 RID: 848
		private static readonly IntPtr NativeFieldInfoPtr__instance;

		// Token: 0x04000351 RID: 849
		private static readonly IntPtr NativeFieldInfoPtr_actionQueueDict;

		// Token: 0x04000352 RID: 850
		private static readonly IntPtr NativeFieldInfoPtr_actionRunnerDict;

		// Token: 0x04000353 RID: 851
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_MainThreadDispatcher_0;

		// Token: 0x04000354 RID: 852
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_Void_0;

		// Token: 0x04000355 RID: 853
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04000356 RID: 854
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_Action_0;

		// Token: 0x04000357 RID: 855
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Static_Void_Action_UpdateType_0;

		// Token: 0x04000358 RID: 856
		private static readonly IntPtr NativeMethodInfoPtr_HandleActions_Private_Void_UpdateType_0;

		// Token: 0x04000359 RID: 857
		private static readonly IntPtr NativeMethodInfoPtr_FixedUpdate_Private_Void_0;

		// Token: 0x0400035A RID: 858
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400035B RID: 859
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Private_Void_0;

		// Token: 0x0400035C RID: 860
		private static readonly IntPtr NativeMethodInfoPtr_ThreadSleep_Public_Static_Void_Int32_0;

		// Token: 0x0400035D RID: 861
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020000AC RID: 172
		public enum UpdateType
		{
			// Token: 0x0400035F RID: 863
			FixedUpdate,
			// Token: 0x04000360 RID: 864
			Update,
			// Token: 0x04000361 RID: 865
			LateUpdate
		}

		// Token: 0x020000AD RID: 173
		public sealed class UpdateEvent : MulticastDelegate
		{
			// Token: 0x060004FC RID: 1276 RVA: 0x000181F4 File Offset: 0x000163F4
			[CallerCount(1182)]
			[CachedScanResults(RefRangeStart = 159423, RefRangeEnd = 160605, XrefRangeStart = 159423, XrefRangeEnd = 160605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UpdateEvent(global::Il2CppSystem.Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MainThreadDispatcher.UpdateEvent>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MainThreadDispatcher.UpdateEvent.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060004FD RID: 1277 RVA: 0x0001826C File Offset: 0x0001646C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Invoke()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MainThreadDispatcher.UpdateEvent.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060004FE RID: 1278 RVA: 0x000182B0 File Offset: 0x000164B0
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MainThreadDispatcher.UpdateEvent.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x060004FF RID: 1279 RVA: 0x00018338 File Offset: 0x00016538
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MainThreadDispatcher.UpdateEvent.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000500 RID: 1280 RVA: 0x00018394 File Offset: 0x00016594
			// Note: this type is marked as 'beforefieldinit'.
			static UpdateEvent()
			{
				Il2CppClassPointerStore<MainThreadDispatcher.UpdateEvent>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MainThreadDispatcher>.NativeClassPtr, "UpdateEvent");
				MainThreadDispatcher.UpdateEvent.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainThreadDispatcher.UpdateEvent>.NativeClassPtr, 100663786);
				MainThreadDispatcher.UpdateEvent.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainThreadDispatcher.UpdateEvent>.NativeClassPtr, 100663787);
				MainThreadDispatcher.UpdateEvent.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainThreadDispatcher.UpdateEvent>.NativeClassPtr, 100663788);
				MainThreadDispatcher.UpdateEvent.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MainThreadDispatcher.UpdateEvent>.NativeClassPtr, 100663789);
			}

			// Token: 0x06000501 RID: 1281 RVA: 0x0000A399 File Offset: 0x00008599
			public UpdateEvent(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000502 RID: 1282 RVA: 0x00018405 File Offset: 0x00016605
			public static implicit operator MainThreadDispatcher.UpdateEvent(Action A_0)
			{
				return DelegateSupport.ConvertDelegate<MainThreadDispatcher.UpdateEvent>(A_0);
			}

			// Token: 0x06000503 RID: 1283 RVA: 0x0001840D File Offset: 0x0001660D
			public static MainThreadDispatcher.UpdateEvent operator +(MainThreadDispatcher.UpdateEvent A_0, MainThreadDispatcher.UpdateEvent A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<MainThreadDispatcher.UpdateEvent>();
			}

			// Token: 0x06000504 RID: 1284 RVA: 0x0001841B File Offset: 0x0001661B
			public static MainThreadDispatcher.UpdateEvent operator -(MainThreadDispatcher.UpdateEvent A_0, MainThreadDispatcher.UpdateEvent A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<MainThreadDispatcher.UpdateEvent>();
				}
				return delegate2;
			}

			// Token: 0x04000362 RID: 866
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000363 RID: 867
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0;

			// Token: 0x04000364 RID: 868
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0;

			// Token: 0x04000365 RID: 869
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}
	}
}
