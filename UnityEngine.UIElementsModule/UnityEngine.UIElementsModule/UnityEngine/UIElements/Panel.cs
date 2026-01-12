using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Profiling;

namespace UnityEngine.UIElements
{
	// Token: 0x0200005D RID: 93
	public class Panel : BaseVisualElementPanel
	{
		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x000144C0 File Offset: 0x000126C0
		public unsafe override VisualElement visualTree
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Panel.NativeMethodInfoPtr_get_visualTree_Public_Virtual_Final_get_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x00014518 File Offset: 0x00012718
		// (set) Token: 0x06000409 RID: 1033 RVA: 0x00014570 File Offset: 0x00012770
		public unsafe override EventDispatcher dispatcher
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Panel.NativeMethodInfoPtr_get_dispatcher_Public_Virtual_Final_get_EventDispatcher_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventDispatcher>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Panel.NativeMethodInfoPtr_set_dispatcher_Public_Virtual_Final_set_Void_EventDispatcher_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x000145CC File Offset: 0x000127CC
		public unsafe TimerEventScheduler timerEventScheduler
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624049, XrefRangeEnd = 624073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Panel.NativeMethodInfoPtr_get_timerEventScheduler_Public_get_TimerEventScheduler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimerEventScheduler>(intPtr3) : null;
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x00014624 File Offset: 0x00012824
		public unsafe override IScheduler scheduler
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Panel.NativeMethodInfoPtr_get_scheduler_Internal_Virtual_get_IScheduler_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IScheduler>(intPtr3) : null;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x00014688 File Offset: 0x00012888
		// (set) Token: 0x0600040D RID: 1037 RVA: 0x000146EC File Offset: 0x000128EC
		public unsafe override IStylePropertyAnimationSystem styleAnimationSystem
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Panel.NativeMethodInfoPtr_get_styleAnimationSystem_Internal_Virtual_get_IStylePropertyAnimationSystem_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IStylePropertyAnimationSystem>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624073, XrefRangeEnd = 624077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Panel.NativeMethodInfoPtr_set_styleAnimationSystem_Internal_Virtual_set_Void_IStylePropertyAnimationSystem_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x00014750 File Offset: 0x00012950
		// (set) Token: 0x0600040F RID: 1039 RVA: 0x000147B4 File Offset: 0x000129B4
		public unsafe override ScriptableObject ownerObject
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Panel.NativeMethodInfoPtr_get_ownerObject_Public_Virtual_get_ScriptableObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ScriptableObject>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624077, XrefRangeEnd = 624078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Panel.NativeMethodInfoPtr_set_ownerObject_Protected_Virtual_set_Void_ScriptableObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x00014818 File Offset: 0x00012A18
		// (set) Token: 0x06000411 RID: 1041 RVA: 0x00014874 File Offset: 0x00012A74
		public unsafe override ContextType contextType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Panel.NativeMethodInfoPtr_get_contextType_Public_Virtual_get_ContextType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Panel.NativeMethodInfoPtr_set_contextType_Protected_Virtual_set_Void_ContextType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x000148D4 File Offset: 0x00012AD4
		// (set) Token: 0x06000476 RID: 1142 RVA: 0x00003789 File Offset: 0x00001989
		public unsafe override SavePersistentViewData saveViewData
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Panel.NativeMethodInfoPtr_get_saveViewData_Public_Virtual_get_SavePersistentViewData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SavePersistentViewData>(intPtr3) : null;
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x00014938 File Offset: 0x00012B38
		// (set) Token: 0x06000477 RID: 1143 RVA: 0x00003789 File Offset: 0x00001989
		public unsafe override GetViewDataDictionary getViewDataDictionary
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Panel.NativeMethodInfoPtr_get_getViewDataDictionary_Public_Virtual_get_GetViewDataDictionary_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GetViewDataDictionary>(intPtr3) : null;
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x0001499C File Offset: 0x00012B9C
		// (set) Token: 0x06000415 RID: 1045 RVA: 0x000149F4 File Offset: 0x00012BF4
		public unsafe override FocusController focusController
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Panel.NativeMethodInfoPtr_get_focusController_Public_Virtual_Final_get_FocusController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FocusController>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624078, XrefRangeEnd = 624079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Panel.NativeMethodInfoPtr_set_focusController_Public_Virtual_Final_set_Void_FocusController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x00014A50 File Offset: 0x00012C50
		// (set) Token: 0x06000417 RID: 1047 RVA: 0x00014AAC File Offset: 0x00012CAC
		public unsafe override EventInterests IMGUIEventInterests
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Panel.NativeMethodInfoPtr_get_IMGUIEventInterests_Public_Virtual_get_EventInterests_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Panel.NativeMethodInfoPtr_set_IMGUIEventInterests_Public_Virtual_set_Void_EventInterests_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x00014B0C File Offset: 0x00012D0C
		// (set) Token: 0x06000478 RID: 1144 RVA: 0x00003789 File Offset: 0x00001989
		public unsafe static LoadResourceFunction loadResourceFunc
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624079, XrefRangeEnd = 624083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Panel.NativeMethodInfoPtr_get_loadResourceFunc_Private_Static_get_LoadResourceFunction_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LoadResourceFunction>(intPtr3) : null;
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x00014B54 File Offset: 0x00012D54
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 624097, RefRangeEnd = 624104, XrefRangeStart = 624083, XrefRangeEnd = 624097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object LoadResource(string pathName, Type type, float dpiScaling)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pathName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dpiScaling;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Panel.NativeMethodInfoPtr_LoadResource_Internal_Static_Object_String_Type_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x00014BE0 File Offset: 0x00012DE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 624106, RefRangeEnd = 624107, XrefRangeStart = 624104, XrefRangeEnd = 624106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Focus()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Panel.NativeMethodInfoPtr_Focus_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x00014C24 File Offset: 0x00012E24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 624110, RefRangeEnd = 624111, XrefRangeStart = 624107, XrefRangeEnd = 624110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Blur()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Panel.NativeMethodInfoPtr_Blur_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x00014C68 File Offset: 0x00012E68
		// (set) Token: 0x0600041D RID: 1053 RVA: 0x00014CB4 File Offset: 0x00012EB4
		public unsafe string name
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 624111, RefRangeEnd = 624113, XrefRangeStart = 624111, XrefRangeEnd = 624111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Panel.NativeMethodInfoPtr_get_name_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 624115, RefRangeEnd = 624116, XrefRangeStart = 624113, XrefRangeEnd = 624115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Panel.NativeMethodInfoPtr_set_name_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00014D10 File Offset: 0x00012F10
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 624152, RefRangeEnd = 624154, XrefRangeStart = 624116, XrefRangeEnd = 624152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateMarkers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Panel.NativeMethodInfoPtr_CreateMarkers_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x00014D54 File Offset: 0x00012F54
		// (set) Token: 0x06000479 RID: 1145 RVA: 0x00003789 File Offset: 0x00001989
		public unsafe static TimeMsFunction TimeSinceStartup
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624154, XrefRangeEnd = 624158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Panel.NativeMethodInfoPtr_get_TimeSinceStartup_Private_Static_get_TimeMsFunction_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimeMsFunction>(intPtr3) : null;
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000420 RID: 1056 RVA: 0x00014D9C File Offset: 0x00012F9C
		// (set) Token: 0x06000421 RID: 1057 RVA: 0x00014DF8 File Offset: 0x00012FF8
		public unsafe override int IMGUIContainersCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Panel.NativeMethodInfoPtr_get_IMGUIContainersCount_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 624158, RefRangeEnd = 624159, XrefRangeStart = 624158, XrefRangeEnd = 624158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Panel.NativeMethodInfoPtr_set_IMGUIContainersCount_Public_Virtual_set_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x00014E58 File Offset: 0x00013058
		// (set) Token: 0x0600047A RID: 1146 RVA: 0x00003789 File Offset: 0x00001989
		public unsafe override IMGUIContainer rootIMGUIContainer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Panel.NativeMethodInfoPtr_get_rootIMGUIContainer_Public_Virtual_get_IMGUIContainer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMGUIContainer>(intPtr3) : null;
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x00014EBC File Offset: 0x000130BC
		public unsafe override uint version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Panel.NativeMethodInfoPtr_get_version_Internal_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x00014F18 File Offset: 0x00013118
		public unsafe override uint hierarchyVersion
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Panel.NativeMethodInfoPtr_get_hierarchyVersion_Internal_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x00014F74 File Offset: 0x00013174
		// (set) Token: 0x0600047C RID: 1148 RVA: 0x00016700 File Offset: 0x00014900
		public unsafe override Shader standardShader
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Panel.NativeMethodInfoPtr_get_standardShader_Internal_Virtual_get_Shader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr3) : null;
			}
			set
			{
				bool flag = this.m_StandardShader != value;
				if (flag)
				{
					this.m_StandardShader = value;
					base.InvokeStandardShaderChanged();
				}
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000426 RID: 1062 RVA: 0x00014FD8 File Offset: 0x000131D8
		// (set) Token: 0x06000427 RID: 1063 RVA: 0x0001503C File Offset: 0x0001323C
		public unsafe override AtlasBase atlas
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Panel.NativeMethodInfoPtr_get_atlas_Public_Virtual_get_AtlasBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AtlasBase>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624159, XrefRangeEnd = 624160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Panel.NativeMethodInfoPtr_set_atlas_Public_Virtual_set_Void_AtlasBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x000150A0 File Offset: 0x000132A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 624256, RefRangeEnd = 624257, XrefRangeStart = 624160, XrefRangeEnd = 624256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Panel(ScriptableObject ownerObject, ContextType contextType, EventDispatcher dispatcher)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Panel>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ownerObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref contextType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dispatcher);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Panel.NativeMethodInfoPtr__ctor_Public_Void_ScriptableObject_ContextType_EventDispatcher_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x00015130 File Offset: 0x00013330
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624257, XrefRangeEnd = 624272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Panel.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x00015190 File Offset: 0x00013390
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 624280, RefRangeEnd = 624293, XrefRangeStart = 624272, XrefRangeEnd = 624280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long TimeSinceStartupMs()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Panel.NativeMethodInfoPtr_TimeSinceStartupMs_Public_Static_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x000151D4 File Offset: 0x000133D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624293, XrefRangeEnd = 624294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long DefaultTimeSinceStartupMs()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Panel.NativeMethodInfoPtr_DefaultTimeSinceStartupMs_Internal_Static_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00015218 File Offset: 0x00013418
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624294, XrefRangeEnd = 624298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VisualElement PickAll(VisualElement root, Vector2 point, List<VisualElement> picked = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(root);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref point;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(picked);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Panel.NativeMethodInfoPtr_PickAll_Private_Static_VisualElement_VisualElement_Vector2_List_1_VisualElement_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x000152A4 File Offset: 0x000134A4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 624317, RefRangeEnd = 624321, XrefRangeStart = 624298, XrefRangeEnd = 624317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VisualElement PerformPick(VisualElement root, Vector2 point, List<VisualElement> picked = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(root);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref point;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(picked);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Panel.NativeMethodInfoPtr_PerformPick_Private_Static_VisualElement_VisualElement_Vector2_List_1_VisualElement_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x00015330 File Offset: 0x00013530
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624321, XrefRangeEnd = 624330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override VisualElement PickAll(Vector2 point, List<VisualElement> picked)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref point;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(picked);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Panel.NativeMethodInfoPtr_PickAll_Public_Virtual_VisualElement_Vector2_List_1_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x000153BC File Offset: 0x000135BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624330, XrefRangeEnd = 624346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override VisualElement Pick(Vector2 point)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref point;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Panel.NativeMethodInfoPtr_Pick_Public_Virtual_VisualElement_Vector2_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00015430 File Offset: 0x00013630
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624346, XrefRangeEnd = 624349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ValidateLayout()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Panel.NativeMethodInfoPtr_ValidateLayout_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x00015480 File Offset: 0x00013680
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624349, XrefRangeEnd = 624351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateAnimations()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Panel.NativeMethodInfoPtr_UpdateAnimations_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x000154D0 File Offset: 0x000136D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624351, XrefRangeEnd = 624353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateBindings()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Panel.NativeMethodInfoPtr_UpdateBindings_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00015520 File Offset: 0x00013720
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624353, XrefRangeEnd = 624355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ApplyStyles()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Panel.NativeMethodInfoPtr_ApplyStyles_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00015570 File Offset: 0x00013770
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624355, XrefRangeEnd = 624361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateForRepaint()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Panel.NativeMethodInfoPtr_UpdateForRepaint_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x000155B4 File Offset: 0x000137B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 624390, RefRangeEnd = 624391, XrefRangeStart = 624361, XrefRangeEnd = 624390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Repaint(Event e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Panel.NativeMethodInfoPtr_Repaint_Public_Virtual_Void_Event_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00015618 File Offset: 0x00013818
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624391, XrefRangeEnd = 624392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref versionChangeType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Panel.NativeMethodInfoPtr_OnVersionChanged_Internal_Virtual_Void_VisualElement_VersionChangeType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00015690 File Offset: 0x00013890
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624392, XrefRangeEnd = 624394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IVisualTreeUpdater GetUpdater(VisualTreeUpdatePhase phase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref phase;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Panel.NativeMethodInfoPtr_GetUpdater_Internal_Virtual_IVisualTreeUpdater_VisualTreeUpdatePhase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IVisualTreeUpdater>(intPtr3) : null;
			}
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x00015704 File Offset: 0x00013904
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 624402, RefRangeEnd = 624404, XrefRangeStart = 624394, XrefRangeEnd = 624402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2Int _Pick_g__PixelOf_99_0(Vector2 p)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref p;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Panel.NativeMethodInfoPtr__Pick_g__PixelOf_99_0_Internal_Static_Vector2Int_Vector2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x00015758 File Offset: 0x00013958
		// Note: this type is marked as 'beforefieldinit'.
		static Panel()
		{
			Il2CppClassPointerStore<Panel>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "Panel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Panel>.NativeClassPtr);
			Panel.NativeFieldInfoPtr_m_RootContainer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Panel>.NativeClassPtr, "m_RootContainer");
			Panel.NativeFieldInfoPtr_m_VisualTreeUpdater = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Panel>.NativeClassPtr, "m_VisualTreeUpdater");
			Panel.NativeFieldInfoPtr_m_StylePropertyAnimationSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Panel>.NativeClassPtr, "m_StylePropertyAnimationSystem");
			Panel.NativeFieldInfoPtr_m_PanelName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Panel>.NativeClassPtr, "m_PanelName");
			Panel.NativeFieldInfoPtr_m_Version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Panel>.NativeClassPtr, "m_Version");
			Panel.NativeFieldInfoPtr_m_RepaintVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Panel>.NativeClassPtr, "m_RepaintVersion");
			Panel.NativeFieldInfoPtr_m_HierarchyVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Panel>.NativeClassPtr, "m_HierarchyVersion");
			Panel.NativeFieldInfoPtr_m_MarkerBeforeUpdate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Panel>.NativeClassPtr, "m_MarkerBeforeUpdate");
			Panel.NativeFieldInfoPtr_m_MarkerUpdate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Panel>.NativeClassPtr, "m_MarkerUpdate");
			Panel.NativeFieldInfoPtr_m_MarkerLayout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Panel>.NativeClassPtr, "m_MarkerLayout");
			Panel.NativeFieldInfoPtr_m_MarkerBindings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Panel>.NativeClassPtr, "m_MarkerBindings");
			Panel.NativeFieldInfoPtr_m_MarkerAnimations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Panel>.NativeClassPtr, "m_MarkerAnimations");
			Panel.NativeFieldInfoPtr_s_MarkerPickAll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Panel>.NativeClassPtr, "s_MarkerPickAll");
			Panel.NativeFieldInfoPtr_field_Private_EventDispatcher_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Panel>.NativeClassPtr, "<dispatcher>k__BackingField");
			Panel.NativeFieldInfoPtr_m_Scheduler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Panel>.NativeClassPtr, "m_Scheduler");
			Panel.NativeFieldInfoPtr_field_Private_ScriptableObject_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Panel>.NativeClassPtr, "<ownerObject>k__BackingField");
			Panel.NativeFieldInfoPtr_field_Private_ContextType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Panel>.NativeClassPtr, "<contextType>k__BackingField");
			Panel.NativeFieldInfoPtr_field_Private_SavePersistentViewData_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Panel>.NativeClassPtr, "<saveViewData>k__BackingField");
			Panel.NativeFieldInfoPtr_field_Private_GetViewDataDictionary_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Panel>.NativeClassPtr, "<getViewDataDictionary>k__BackingField");
			Panel.NativeFieldInfoPtr_field_Private_FocusController_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Panel>.NativeClassPtr, "<focusController>k__BackingField");
			Panel.NativeFieldInfoPtr_field_Private_EventInterests_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Panel>.NativeClassPtr, "<IMGUIEventInterests>k__BackingField");
			Panel.NativeFieldInfoPtr_field_Private_Static_LoadResourceFunction_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Panel>.NativeClassPtr, "<loadResourceFunc>k__BackingField");
			Panel.NativeFieldInfoPtr_field_Private_Static_TimeMsFunction_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Panel>.NativeClassPtr, "<TimeSinceStartup>k__BackingField");
			Panel.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Panel>.NativeClassPtr, "<IMGUIContainersCount>k__BackingField");
			Panel.NativeFieldInfoPtr_field_Private_IMGUIContainer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Panel>.NativeClassPtr, "<rootIMGUIContainer>k__BackingField");
			Panel.NativeFieldInfoPtr_m_StandardShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Panel>.NativeClassPtr, "m_StandardShader");
			Panel.NativeFieldInfoPtr_m_Atlas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Panel>.NativeClassPtr, "m_Atlas");
			Panel.NativeFieldInfoPtr_m_ValidatingLayout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Panel>.NativeClassPtr, "m_ValidatingLayout");
			Panel.NativeFieldInfoPtr_beforeAnyRepaint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Panel>.NativeClassPtr, "beforeAnyRepaint");
			Panel.NativeMethodInfoPtr_get_visualTree_Public_Virtual_Final_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663754);
			Panel.NativeMethodInfoPtr_get_dispatcher_Public_Virtual_Final_get_EventDispatcher_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663755);
			Panel.NativeMethodInfoPtr_set_dispatcher_Public_Virtual_Final_set_Void_EventDispatcher_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663756);
			Panel.NativeMethodInfoPtr_get_timerEventScheduler_Public_get_TimerEventScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663757);
			Panel.NativeMethodInfoPtr_get_scheduler_Internal_Virtual_get_IScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663758);
			Panel.NativeMethodInfoPtr_get_styleAnimationSystem_Internal_Virtual_get_IStylePropertyAnimationSystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663759);
			Panel.NativeMethodInfoPtr_set_styleAnimationSystem_Internal_Virtual_set_Void_IStylePropertyAnimationSystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663760);
			Panel.NativeMethodInfoPtr_get_ownerObject_Public_Virtual_get_ScriptableObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663761);
			Panel.NativeMethodInfoPtr_set_ownerObject_Protected_Virtual_set_Void_ScriptableObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663762);
			Panel.NativeMethodInfoPtr_get_contextType_Public_Virtual_get_ContextType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663763);
			Panel.NativeMethodInfoPtr_set_contextType_Protected_Virtual_set_Void_ContextType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663764);
			Panel.NativeMethodInfoPtr_get_saveViewData_Public_Virtual_get_SavePersistentViewData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663765);
			Panel.NativeMethodInfoPtr_get_getViewDataDictionary_Public_Virtual_get_GetViewDataDictionary_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663766);
			Panel.NativeMethodInfoPtr_get_focusController_Public_Virtual_Final_get_FocusController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663767);
			Panel.NativeMethodInfoPtr_set_focusController_Public_Virtual_Final_set_Void_FocusController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663768);
			Panel.NativeMethodInfoPtr_get_IMGUIEventInterests_Public_Virtual_get_EventInterests_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663769);
			Panel.NativeMethodInfoPtr_set_IMGUIEventInterests_Public_Virtual_set_Void_EventInterests_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663770);
			Panel.NativeMethodInfoPtr_get_loadResourceFunc_Private_Static_get_LoadResourceFunction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663771);
			Panel.NativeMethodInfoPtr_LoadResource_Internal_Static_Object_String_Type_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663772);
			Panel.NativeMethodInfoPtr_Focus_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663773);
			Panel.NativeMethodInfoPtr_Blur_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663774);
			Panel.NativeMethodInfoPtr_get_name_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663775);
			Panel.NativeMethodInfoPtr_set_name_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663776);
			Panel.NativeMethodInfoPtr_CreateMarkers_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663777);
			Panel.NativeMethodInfoPtr_get_TimeSinceStartup_Private_Static_get_TimeMsFunction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663778);
			Panel.NativeMethodInfoPtr_get_IMGUIContainersCount_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663779);
			Panel.NativeMethodInfoPtr_set_IMGUIContainersCount_Public_Virtual_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663780);
			Panel.NativeMethodInfoPtr_get_rootIMGUIContainer_Public_Virtual_get_IMGUIContainer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663781);
			Panel.NativeMethodInfoPtr_get_version_Internal_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663782);
			Panel.NativeMethodInfoPtr_get_hierarchyVersion_Internal_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663783);
			Panel.NativeMethodInfoPtr_get_standardShader_Internal_Virtual_get_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663784);
			Panel.NativeMethodInfoPtr_get_atlas_Public_Virtual_get_AtlasBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663785);
			Panel.NativeMethodInfoPtr_set_atlas_Public_Virtual_set_Void_AtlasBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663786);
			Panel.NativeMethodInfoPtr__ctor_Public_Void_ScriptableObject_ContextType_EventDispatcher_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663787);
			Panel.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663788);
			Panel.NativeMethodInfoPtr_TimeSinceStartupMs_Public_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663789);
			Panel.NativeMethodInfoPtr_DefaultTimeSinceStartupMs_Internal_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663790);
			Panel.NativeMethodInfoPtr_PickAll_Private_Static_VisualElement_VisualElement_Vector2_List_1_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663791);
			Panel.NativeMethodInfoPtr_PerformPick_Private_Static_VisualElement_VisualElement_Vector2_List_1_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663792);
			Panel.NativeMethodInfoPtr_PickAll_Public_Virtual_VisualElement_Vector2_List_1_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663793);
			Panel.NativeMethodInfoPtr_Pick_Public_Virtual_VisualElement_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663794);
			Panel.NativeMethodInfoPtr_ValidateLayout_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663795);
			Panel.NativeMethodInfoPtr_UpdateAnimations_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663796);
			Panel.NativeMethodInfoPtr_UpdateBindings_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663797);
			Panel.NativeMethodInfoPtr_ApplyStyles_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663798);
			Panel.NativeMethodInfoPtr_UpdateForRepaint_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663799);
			Panel.NativeMethodInfoPtr_Repaint_Public_Virtual_Void_Event_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663800);
			Panel.NativeMethodInfoPtr_OnVersionChanged_Internal_Virtual_Void_VisualElement_VersionChangeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663801);
			Panel.NativeMethodInfoPtr_GetUpdater_Internal_Virtual_IVisualTreeUpdater_VisualTreeUpdatePhase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663802);
			Panel.NativeMethodInfoPtr__Pick_g__PixelOf_99_0_Internal_Static_Vector2Int_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Panel>.NativeClassPtr, 100663804);
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00015DB4 File Offset: 0x00013FB4
		public Panel(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x00015DC0 File Offset: 0x00013FC0
		// (set) Token: 0x0600043C RID: 1084 RVA: 0x00015DF4 File Offset: 0x00013FF4
		public unsafe VisualElement m_RootContainer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_RootContainer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_RootContainer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x00015E1C File Offset: 0x0001401C
		// (set) Token: 0x0600043E RID: 1086 RVA: 0x00015E50 File Offset: 0x00014050
		public unsafe VisualTreeUpdater m_VisualTreeUpdater
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_VisualTreeUpdater);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualTreeUpdater>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_VisualTreeUpdater), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x00015E78 File Offset: 0x00014078
		// (set) Token: 0x06000440 RID: 1088 RVA: 0x00015EAC File Offset: 0x000140AC
		public unsafe IStylePropertyAnimationSystem m_StylePropertyAnimationSystem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_StylePropertyAnimationSystem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IStylePropertyAnimationSystem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_StylePropertyAnimationSystem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000441 RID: 1089 RVA: 0x00015ED4 File Offset: 0x000140D4
		// (set) Token: 0x06000442 RID: 1090 RVA: 0x00015EFD File Offset: 0x000140FD
		public unsafe string m_PanelName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_PanelName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_PanelName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000443 RID: 1091 RVA: 0x00015F24 File Offset: 0x00014124
		// (set) Token: 0x06000444 RID: 1092 RVA: 0x00015F4C File Offset: 0x0001414C
		public unsafe uint m_Version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_Version);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_Version)) = value;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x00015F70 File Offset: 0x00014170
		// (set) Token: 0x06000446 RID: 1094 RVA: 0x00015F98 File Offset: 0x00014198
		public unsafe uint m_RepaintVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_RepaintVersion);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_RepaintVersion)) = value;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x00015FBC File Offset: 0x000141BC
		// (set) Token: 0x06000448 RID: 1096 RVA: 0x00015FE4 File Offset: 0x000141E4
		public unsafe uint m_HierarchyVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_HierarchyVersion);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_HierarchyVersion)) = value;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x00016008 File Offset: 0x00014208
		// (set) Token: 0x0600044A RID: 1098 RVA: 0x00016030 File Offset: 0x00014230
		public unsafe ProfilerMarker m_MarkerBeforeUpdate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_MarkerBeforeUpdate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_MarkerBeforeUpdate)) = value;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x00016054 File Offset: 0x00014254
		// (set) Token: 0x0600044C RID: 1100 RVA: 0x0001607C File Offset: 0x0001427C
		public unsafe ProfilerMarker m_MarkerUpdate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_MarkerUpdate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_MarkerUpdate)) = value;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x000160A0 File Offset: 0x000142A0
		// (set) Token: 0x0600044E RID: 1102 RVA: 0x000160C8 File Offset: 0x000142C8
		public unsafe ProfilerMarker m_MarkerLayout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_MarkerLayout);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_MarkerLayout)) = value;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x000160EC File Offset: 0x000142EC
		// (set) Token: 0x06000450 RID: 1104 RVA: 0x00016114 File Offset: 0x00014314
		public unsafe ProfilerMarker m_MarkerBindings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_MarkerBindings);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_MarkerBindings)) = value;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000451 RID: 1105 RVA: 0x00016138 File Offset: 0x00014338
		// (set) Token: 0x06000452 RID: 1106 RVA: 0x00016160 File Offset: 0x00014360
		public unsafe ProfilerMarker m_MarkerAnimations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_MarkerAnimations);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_MarkerAnimations)) = value;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000453 RID: 1107 RVA: 0x00016184 File Offset: 0x00014384
		// (set) Token: 0x06000454 RID: 1108 RVA: 0x000161A2 File Offset: 0x000143A2
		public unsafe static ProfilerMarker s_MarkerPickAll
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(Panel.NativeFieldInfoPtr_s_MarkerPickAll, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Panel.NativeFieldInfoPtr_s_MarkerPickAll, (void*)(&value));
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x000161B4 File Offset: 0x000143B4
		// (set) Token: 0x06000456 RID: 1110 RVA: 0x000161E8 File Offset: 0x000143E8
		public unsafe EventDispatcher field_Private_EventDispatcher_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_field_Private_EventDispatcher_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventDispatcher>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_field_Private_EventDispatcher_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000457 RID: 1111 RVA: 0x00016210 File Offset: 0x00014410
		// (set) Token: 0x06000458 RID: 1112 RVA: 0x00016244 File Offset: 0x00014444
		public unsafe TimerEventScheduler m_Scheduler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_Scheduler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimerEventScheduler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_Scheduler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x0001626C File Offset: 0x0001446C
		// (set) Token: 0x0600045A RID: 1114 RVA: 0x000162A0 File Offset: 0x000144A0
		public unsafe ScriptableObject field_Private_ScriptableObject_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_field_Private_ScriptableObject_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptableObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_field_Private_ScriptableObject_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x000162C8 File Offset: 0x000144C8
		// (set) Token: 0x0600045C RID: 1116 RVA: 0x000162F0 File Offset: 0x000144F0
		public unsafe ContextType field_Private_ContextType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_field_Private_ContextType_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_field_Private_ContextType_0)) = value;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x00016314 File Offset: 0x00014514
		// (set) Token: 0x0600045E RID: 1118 RVA: 0x00016348 File Offset: 0x00014548
		public unsafe SavePersistentViewData field_Private_SavePersistentViewData_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_field_Private_SavePersistentViewData_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SavePersistentViewData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_field_Private_SavePersistentViewData_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x00016370 File Offset: 0x00014570
		// (set) Token: 0x06000460 RID: 1120 RVA: 0x000163A4 File Offset: 0x000145A4
		public unsafe GetViewDataDictionary field_Private_GetViewDataDictionary_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_field_Private_GetViewDataDictionary_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GetViewDataDictionary>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_field_Private_GetViewDataDictionary_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x000163CC File Offset: 0x000145CC
		// (set) Token: 0x06000462 RID: 1122 RVA: 0x00016400 File Offset: 0x00014600
		public unsafe FocusController field_Private_FocusController_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_field_Private_FocusController_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FocusController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_field_Private_FocusController_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x00016428 File Offset: 0x00014628
		// (set) Token: 0x06000464 RID: 1124 RVA: 0x00016450 File Offset: 0x00014650
		public unsafe EventInterests field_Private_EventInterests_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_field_Private_EventInterests_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_field_Private_EventInterests_0)) = value;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000465 RID: 1125 RVA: 0x00016474 File Offset: 0x00014674
		// (set) Token: 0x06000466 RID: 1126 RVA: 0x0001649F File Offset: 0x0001469F
		public unsafe static LoadResourceFunction field_Private_Static_LoadResourceFunction_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Panel.NativeFieldInfoPtr_field_Private_Static_LoadResourceFunction_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LoadResourceFunction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Panel.NativeFieldInfoPtr_field_Private_Static_LoadResourceFunction_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x000164B4 File Offset: 0x000146B4
		// (set) Token: 0x06000468 RID: 1128 RVA: 0x000164DF File Offset: 0x000146DF
		public unsafe static TimeMsFunction field_Private_Static_TimeMsFunction_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Panel.NativeFieldInfoPtr_field_Private_Static_TimeMsFunction_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeMsFunction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Panel.NativeFieldInfoPtr_field_Private_Static_TimeMsFunction_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x000164F4 File Offset: 0x000146F4
		// (set) Token: 0x0600046A RID: 1130 RVA: 0x0001651C File Offset: 0x0001471C
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x0600046B RID: 1131 RVA: 0x00016540 File Offset: 0x00014740
		// (set) Token: 0x0600046C RID: 1132 RVA: 0x00016574 File Offset: 0x00014774
		public unsafe IMGUIContainer field_Private_IMGUIContainer_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_field_Private_IMGUIContainer_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMGUIContainer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_field_Private_IMGUIContainer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600046D RID: 1133 RVA: 0x0001659C File Offset: 0x0001479C
		// (set) Token: 0x0600046E RID: 1134 RVA: 0x000165D0 File Offset: 0x000147D0
		public unsafe Shader m_StandardShader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_StandardShader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_StandardShader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x000165F8 File Offset: 0x000147F8
		// (set) Token: 0x06000470 RID: 1136 RVA: 0x0001662C File Offset: 0x0001482C
		public unsafe AtlasBase m_Atlas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_Atlas);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AtlasBase>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_Atlas), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000471 RID: 1137 RVA: 0x00016654 File Offset: 0x00014854
		// (set) Token: 0x06000472 RID: 1138 RVA: 0x0001667C File Offset: 0x0001487C
		public unsafe bool m_ValidatingLayout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_ValidatingLayout);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Panel.NativeFieldInfoPtr_m_ValidatingLayout)) = value;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x000166A0 File Offset: 0x000148A0
		// (set) Token: 0x06000474 RID: 1140 RVA: 0x000166CB File Offset: 0x000148CB
		public unsafe static Action<Panel> beforeAnyRepaint
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Panel.NativeFieldInfoPtr_beforeAnyRepaint, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Panel>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Panel.NativeFieldInfoPtr_beforeAnyRepaint, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x000166E0 File Offset: 0x000148E0
		public VisualTreeUpdater visualTreeUpdater
		{
			get
			{
				return this.m_VisualTreeUpdater;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x000166F8 File Offset: 0x000148F8
		public override uint repaintVersion
		{
			get
			{
				return this.m_RepaintVersion;
			}
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00016730 File Offset: 0x00014930
		public static Panel CreateEditorPanel(ScriptableObject ownerObject)
		{
			return new Panel(ownerObject, ContextType.Editor, EventDispatcher.CreateDefault());
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00016750 File Offset: 0x00014950
		public static VisualElement PickAllWithoutValidatingLayout(VisualElement root, Vector2 point)
		{
			return Panel.PickAll(root, point, null);
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00003789 File Offset: 0x00001989
		public static void add_beforeAnyRepaint(Action<Panel> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00003789 File Offset: 0x00001989
		public static void remove_beforeAnyRepaint(Action<Panel> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x0001676A File Offset: 0x0001496A
		public override void SetUpdater(IVisualTreeUpdater updater, VisualTreeUpdatePhase phase)
		{
			this.m_VisualTreeUpdater.SetUpdater(updater, phase);
		}

		// Token: 0x040002E0 RID: 736
		private static readonly IntPtr NativeFieldInfoPtr_m_RootContainer;

		// Token: 0x040002E1 RID: 737
		private static readonly IntPtr NativeFieldInfoPtr_m_VisualTreeUpdater;

		// Token: 0x040002E2 RID: 738
		private static readonly IntPtr NativeFieldInfoPtr_m_StylePropertyAnimationSystem;

		// Token: 0x040002E3 RID: 739
		private static readonly IntPtr NativeFieldInfoPtr_m_PanelName;

		// Token: 0x040002E4 RID: 740
		private static readonly IntPtr NativeFieldInfoPtr_m_Version;

		// Token: 0x040002E5 RID: 741
		private static readonly IntPtr NativeFieldInfoPtr_m_RepaintVersion;

		// Token: 0x040002E6 RID: 742
		private static readonly IntPtr NativeFieldInfoPtr_m_HierarchyVersion;

		// Token: 0x040002E7 RID: 743
		private static readonly IntPtr NativeFieldInfoPtr_m_MarkerBeforeUpdate;

		// Token: 0x040002E8 RID: 744
		private static readonly IntPtr NativeFieldInfoPtr_m_MarkerUpdate;

		// Token: 0x040002E9 RID: 745
		private static readonly IntPtr NativeFieldInfoPtr_m_MarkerLayout;

		// Token: 0x040002EA RID: 746
		private static readonly IntPtr NativeFieldInfoPtr_m_MarkerBindings;

		// Token: 0x040002EB RID: 747
		private static readonly IntPtr NativeFieldInfoPtr_m_MarkerAnimations;

		// Token: 0x040002EC RID: 748
		private static readonly IntPtr NativeFieldInfoPtr_s_MarkerPickAll;

		// Token: 0x040002ED RID: 749
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_EventDispatcher_0;

		// Token: 0x040002EE RID: 750
		private static readonly IntPtr NativeFieldInfoPtr_m_Scheduler;

		// Token: 0x040002EF RID: 751
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ScriptableObject_0;

		// Token: 0x040002F0 RID: 752
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ContextType_0;

		// Token: 0x040002F1 RID: 753
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_SavePersistentViewData_0;

		// Token: 0x040002F2 RID: 754
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_GetViewDataDictionary_0;

		// Token: 0x040002F3 RID: 755
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_FocusController_0;

		// Token: 0x040002F4 RID: 756
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_EventInterests_0;

		// Token: 0x040002F5 RID: 757
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_LoadResourceFunction_0;

		// Token: 0x040002F6 RID: 758
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_TimeMsFunction_0;

		// Token: 0x040002F7 RID: 759
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x040002F8 RID: 760
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IMGUIContainer_0;

		// Token: 0x040002F9 RID: 761
		private static readonly IntPtr NativeFieldInfoPtr_m_StandardShader;

		// Token: 0x040002FA RID: 762
		private static readonly IntPtr NativeFieldInfoPtr_m_Atlas;

		// Token: 0x040002FB RID: 763
		private static readonly IntPtr NativeFieldInfoPtr_m_ValidatingLayout;

		// Token: 0x040002FC RID: 764
		private static readonly IntPtr NativeFieldInfoPtr_beforeAnyRepaint;

		// Token: 0x040002FD RID: 765
		private static readonly IntPtr NativeMethodInfoPtr_get_visualTree_Public_Virtual_Final_get_VisualElement_0;

		// Token: 0x040002FE RID: 766
		private static readonly IntPtr NativeMethodInfoPtr_get_dispatcher_Public_Virtual_Final_get_EventDispatcher_0;

		// Token: 0x040002FF RID: 767
		private static readonly IntPtr NativeMethodInfoPtr_set_dispatcher_Public_Virtual_Final_set_Void_EventDispatcher_0;

		// Token: 0x04000300 RID: 768
		private static readonly IntPtr NativeMethodInfoPtr_get_timerEventScheduler_Public_get_TimerEventScheduler_0;

		// Token: 0x04000301 RID: 769
		private static readonly IntPtr NativeMethodInfoPtr_get_scheduler_Internal_Virtual_get_IScheduler_0;

		// Token: 0x04000302 RID: 770
		private static readonly IntPtr NativeMethodInfoPtr_get_styleAnimationSystem_Internal_Virtual_get_IStylePropertyAnimationSystem_0;

		// Token: 0x04000303 RID: 771
		private static readonly IntPtr NativeMethodInfoPtr_set_styleAnimationSystem_Internal_Virtual_set_Void_IStylePropertyAnimationSystem_0;

		// Token: 0x04000304 RID: 772
		private static readonly IntPtr NativeMethodInfoPtr_get_ownerObject_Public_Virtual_get_ScriptableObject_0;

		// Token: 0x04000305 RID: 773
		private static readonly IntPtr NativeMethodInfoPtr_set_ownerObject_Protected_Virtual_set_Void_ScriptableObject_0;

		// Token: 0x04000306 RID: 774
		private static readonly IntPtr NativeMethodInfoPtr_get_contextType_Public_Virtual_get_ContextType_0;

		// Token: 0x04000307 RID: 775
		private static readonly IntPtr NativeMethodInfoPtr_set_contextType_Protected_Virtual_set_Void_ContextType_0;

		// Token: 0x04000308 RID: 776
		private static readonly IntPtr NativeMethodInfoPtr_get_saveViewData_Public_Virtual_get_SavePersistentViewData_0;

		// Token: 0x04000309 RID: 777
		private static readonly IntPtr NativeMethodInfoPtr_get_getViewDataDictionary_Public_Virtual_get_GetViewDataDictionary_0;

		// Token: 0x0400030A RID: 778
		private static readonly IntPtr NativeMethodInfoPtr_get_focusController_Public_Virtual_Final_get_FocusController_0;

		// Token: 0x0400030B RID: 779
		private static readonly IntPtr NativeMethodInfoPtr_set_focusController_Public_Virtual_Final_set_Void_FocusController_0;

		// Token: 0x0400030C RID: 780
		private static readonly IntPtr NativeMethodInfoPtr_get_IMGUIEventInterests_Public_Virtual_get_EventInterests_0;

		// Token: 0x0400030D RID: 781
		private static readonly IntPtr NativeMethodInfoPtr_set_IMGUIEventInterests_Public_Virtual_set_Void_EventInterests_0;

		// Token: 0x0400030E RID: 782
		private static readonly IntPtr NativeMethodInfoPtr_get_loadResourceFunc_Private_Static_get_LoadResourceFunction_0;

		// Token: 0x0400030F RID: 783
		private static readonly IntPtr NativeMethodInfoPtr_LoadResource_Internal_Static_Object_String_Type_Single_0;

		// Token: 0x04000310 RID: 784
		private static readonly IntPtr NativeMethodInfoPtr_Focus_Internal_Void_0;

		// Token: 0x04000311 RID: 785
		private static readonly IntPtr NativeMethodInfoPtr_Blur_Internal_Void_0;

		// Token: 0x04000312 RID: 786
		private static readonly IntPtr NativeMethodInfoPtr_get_name_Internal_get_String_0;

		// Token: 0x04000313 RID: 787
		private static readonly IntPtr NativeMethodInfoPtr_set_name_Internal_set_Void_String_0;

		// Token: 0x04000314 RID: 788
		private static readonly IntPtr NativeMethodInfoPtr_CreateMarkers_Private_Void_0;

		// Token: 0x04000315 RID: 789
		private static readonly IntPtr NativeMethodInfoPtr_get_TimeSinceStartup_Private_Static_get_TimeMsFunction_0;

		// Token: 0x04000316 RID: 790
		private static readonly IntPtr NativeMethodInfoPtr_get_IMGUIContainersCount_Public_Virtual_get_Int32_0;

		// Token: 0x04000317 RID: 791
		private static readonly IntPtr NativeMethodInfoPtr_set_IMGUIContainersCount_Public_Virtual_set_Void_Int32_0;

		// Token: 0x04000318 RID: 792
		private static readonly IntPtr NativeMethodInfoPtr_get_rootIMGUIContainer_Public_Virtual_get_IMGUIContainer_0;

		// Token: 0x04000319 RID: 793
		private static readonly IntPtr NativeMethodInfoPtr_get_version_Internal_Virtual_get_UInt32_0;

		// Token: 0x0400031A RID: 794
		private static readonly IntPtr NativeMethodInfoPtr_get_hierarchyVersion_Internal_Virtual_get_UInt32_0;

		// Token: 0x0400031B RID: 795
		private static readonly IntPtr NativeMethodInfoPtr_get_standardShader_Internal_Virtual_get_Shader_0;

		// Token: 0x0400031C RID: 796
		private static readonly IntPtr NativeMethodInfoPtr_get_atlas_Public_Virtual_get_AtlasBase_0;

		// Token: 0x0400031D RID: 797
		private static readonly IntPtr NativeMethodInfoPtr_set_atlas_Public_Virtual_set_Void_AtlasBase_0;

		// Token: 0x0400031E RID: 798
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ScriptableObject_ContextType_EventDispatcher_0;

		// Token: 0x0400031F RID: 799
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;

		// Token: 0x04000320 RID: 800
		private static readonly IntPtr NativeMethodInfoPtr_TimeSinceStartupMs_Public_Static_Int64_0;

		// Token: 0x04000321 RID: 801
		private static readonly IntPtr NativeMethodInfoPtr_DefaultTimeSinceStartupMs_Internal_Static_Int64_0;

		// Token: 0x04000322 RID: 802
		private static readonly IntPtr NativeMethodInfoPtr_PickAll_Private_Static_VisualElement_VisualElement_Vector2_List_1_VisualElement_0;

		// Token: 0x04000323 RID: 803
		private static readonly IntPtr NativeMethodInfoPtr_PerformPick_Private_Static_VisualElement_VisualElement_Vector2_List_1_VisualElement_0;

		// Token: 0x04000324 RID: 804
		private static readonly IntPtr NativeMethodInfoPtr_PickAll_Public_Virtual_VisualElement_Vector2_List_1_VisualElement_0;

		// Token: 0x04000325 RID: 805
		private static readonly IntPtr NativeMethodInfoPtr_Pick_Public_Virtual_VisualElement_Vector2_0;

		// Token: 0x04000326 RID: 806
		private static readonly IntPtr NativeMethodInfoPtr_ValidateLayout_Public_Virtual_Void_0;

		// Token: 0x04000327 RID: 807
		private static readonly IntPtr NativeMethodInfoPtr_UpdateAnimations_Public_Virtual_Void_0;

		// Token: 0x04000328 RID: 808
		private static readonly IntPtr NativeMethodInfoPtr_UpdateBindings_Public_Virtual_Void_0;

		// Token: 0x04000329 RID: 809
		private static readonly IntPtr NativeMethodInfoPtr_ApplyStyles_Public_Virtual_Void_0;

		// Token: 0x0400032A RID: 810
		private static readonly IntPtr NativeMethodInfoPtr_UpdateForRepaint_Private_Void_0;

		// Token: 0x0400032B RID: 811
		private static readonly IntPtr NativeMethodInfoPtr_Repaint_Public_Virtual_Void_Event_0;

		// Token: 0x0400032C RID: 812
		private static readonly IntPtr NativeMethodInfoPtr_OnVersionChanged_Internal_Virtual_Void_VisualElement_VersionChangeType_0;

		// Token: 0x0400032D RID: 813
		private static readonly IntPtr NativeMethodInfoPtr_GetUpdater_Internal_Virtual_IVisualTreeUpdater_VisualTreeUpdatePhase_0;

		// Token: 0x0400032E RID: 814
		private static readonly IntPtr NativeMethodInfoPtr__Pick_g__PixelOf_99_0_Internal_Static_Vector2Int_Vector2_0;
	}
}
