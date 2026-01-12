using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020001D0 RID: 464
	public class EventBase : Object
	{
		// Token: 0x060018C8 RID: 6344 RVA: 0x000754F8 File Offset: 0x000736F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 649152, XrefRangeEnd = 649154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long RegisterEventType()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_RegisterEventType_Protected_Static_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x060018C9 RID: 6345 RVA: 0x0007553C File Offset: 0x0007373C
		public unsafe virtual long eventTypeId
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventBase.NativeMethodInfoPtr_get_eventTypeId_Public_Virtual_New_get_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x060018CA RID: 6346 RVA: 0x00075598 File Offset: 0x00073798
		// (set) Token: 0x060018CB RID: 6347 RVA: 0x000755E8 File Offset: 0x000737E8
		public unsafe long timestamp
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_get_timestamp_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_set_timestamp_Private_set_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x060018CC RID: 6348 RVA: 0x0007563C File Offset: 0x0007383C
		// (set) Token: 0x060018CD RID: 6349 RVA: 0x0007568C File Offset: 0x0007388C
		public unsafe ulong eventId
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_get_eventId_Internal_get_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_set_eventId_Private_set_Void_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x0600192D RID: 6445 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x060018CE RID: 6350 RVA: 0x000756E0 File Offset: 0x000738E0
		public unsafe ulong triggerEventId
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 172953, RefRangeEnd = 172954, XrefRangeStart = 172953, XrefRangeEnd = 172954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_set_triggerEventId_Private_set_Void_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060018CF RID: 6351 RVA: 0x00075734 File Offset: 0x00073934
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 172953, RefRangeEnd = 172954, XrefRangeStart = 172953, XrefRangeEnd = 172954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTriggerEventId(ulong id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_SetTriggerEventId_Internal_Void_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x060018D0 RID: 6352 RVA: 0x00075788 File Offset: 0x00073988
		// (set) Token: 0x060018D1 RID: 6353 RVA: 0x000757D8 File Offset: 0x000739D8
		public unsafe EventBase.EventPropagation propagation
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_get_propagation_Internal_get_EventPropagation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_set_propagation_Internal_set_Void_EventPropagation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x060018D2 RID: 6354 RVA: 0x0007582C File Offset: 0x00073A2C
		// (set) Token: 0x060018D3 RID: 6355 RVA: 0x00075884 File Offset: 0x00073A84
		public unsafe PropagationPaths path
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 649163, RefRangeEnd = 649174, XrefRangeStart = 649154, XrefRangeEnd = 649163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_get_path_Internal_get_PropagationPaths_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropagationPaths>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 649179, RefRangeEnd = 649180, XrefRangeStart = 649174, XrefRangeEnd = 649179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_set_path_Internal_set_Void_PropagationPaths_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x060018D4 RID: 6356 RVA: 0x000758E0 File Offset: 0x00073AE0
		// (set) Token: 0x060018D5 RID: 6357 RVA: 0x00075930 File Offset: 0x00073B30
		public unsafe EventBase.LifeCycleStatus lifeCycleStatus
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_get_lifeCycleStatus_Private_get_LifeCycleStatus_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_set_lifeCycleStatus_Private_set_Void_LifeCycleStatus_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060018D6 RID: 6358 RVA: 0x00075984 File Offset: 0x00073B84
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void PreDispatch()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventBase.NativeMethodInfoPtr_PreDispatch_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018D7 RID: 6359 RVA: 0x000759D4 File Offset: 0x00073BD4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 334176, RefRangeEnd = 334178, XrefRangeStart = 334176, XrefRangeEnd = 334178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void PreDispatch(IPanel panel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventBase.NativeMethodInfoPtr_PreDispatch_FamOrAssem_Virtual_New_Void_IPanel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060018D8 RID: 6360 RVA: 0x00075A38 File Offset: 0x00073C38
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void PostDispatch()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventBase.NativeMethodInfoPtr_PostDispatch_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018D9 RID: 6361 RVA: 0x00075A88 File Offset: 0x00073C88
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 649180, RefRangeEnd = 649182, XrefRangeStart = 649180, XrefRangeEnd = 649180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void PostDispatch(IPanel panel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventBase.NativeMethodInfoPtr_PostDispatch_FamOrAssem_Virtual_New_Void_IPanel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x060018DA RID: 6362 RVA: 0x00075AEC File Offset: 0x00073CEC
		// (set) Token: 0x0600192E RID: 6446 RVA: 0x000776B8 File Offset: 0x000758B8
		public unsafe bool bubbles
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_get_bubbles_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				if (value)
				{
					this.propagation |= EventBase.EventPropagation.Bubbles;
				}
				else
				{
					this.propagation &= ~EventBase.EventPropagation.Bubbles;
				}
			}
		}

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x060018DB RID: 6363 RVA: 0x00075B3C File Offset: 0x00073D3C
		// (set) Token: 0x0600192F RID: 6447 RVA: 0x000776F0 File Offset: 0x000758F0
		public unsafe bool tricklesDown
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_get_tricklesDown_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				if (value)
				{
					this.propagation |= EventBase.EventPropagation.TricklesDown;
				}
				else
				{
					this.propagation &= ~EventBase.EventPropagation.TricklesDown;
				}
			}
		}

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x060018DC RID: 6364 RVA: 0x00075B8C File Offset: 0x00073D8C
		// (set) Token: 0x060018DD RID: 6365 RVA: 0x00075BDC File Offset: 0x00073DDC
		public unsafe bool skipDisabledElements
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_get_skipDisabledElements_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_set_skipDisabledElements_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x060018DE RID: 6366 RVA: 0x00075C30 File Offset: 0x00073E30
		// (set) Token: 0x060018DF RID: 6367 RVA: 0x00075C80 File Offset: 0x00073E80
		public unsafe bool ignoreCompositeRoots
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 649182, RefRangeEnd = 649183, XrefRangeStart = 649182, XrefRangeEnd = 649182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_get_ignoreCompositeRoots_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 649183, RefRangeEnd = 649186, XrefRangeStart = 649183, XrefRangeEnd = 649183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_set_ignoreCompositeRoots_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x060018E0 RID: 6368 RVA: 0x00075CD4 File Offset: 0x00073ED4
		// (set) Token: 0x060018E1 RID: 6369 RVA: 0x00075D2C File Offset: 0x00073F2C
		public unsafe IEventHandler leafTarget
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_get_leafTarget_Internal_get_IEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEventHandler>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_set_leafTarget_Private_set_Void_IEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x060018E2 RID: 6370 RVA: 0x00075D88 File Offset: 0x00073F88
		// (set) Token: 0x060018E3 RID: 6371 RVA: 0x00075DE0 File Offset: 0x00073FE0
		public unsafe IEventHandler target
		{
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 649186, RefRangeEnd = 649213, XrefRangeStart = 649186, XrefRangeEnd = 649186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_get_target_Public_get_IEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEventHandler>(intPtr3) : null;
			}
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 649215, RefRangeEnd = 649242, XrefRangeStart = 649213, XrefRangeEnd = 649215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_set_target_Public_set_Void_IEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x060018E4 RID: 6372 RVA: 0x00075E3C File Offset: 0x0007403C
		public unsafe List<IEventHandler> skipElements
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_get_skipElements_Internal_get_List_1_IEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<IEventHandler>>(intPtr3) : null;
			}
		}

		// Token: 0x060018E5 RID: 6373 RVA: 0x00075E94 File Offset: 0x00074094
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 649246, RefRangeEnd = 649247, XrefRangeStart = 649242, XrefRangeEnd = 649246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Skip(IEventHandler h)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(h);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_Skip_Internal_Boolean_IEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x060018E6 RID: 6374 RVA: 0x00075EFC File Offset: 0x000740FC
		// (set) Token: 0x060018E7 RID: 6375 RVA: 0x00075F4C File Offset: 0x0007414C
		public unsafe bool isPropagationStopped
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 649247, RefRangeEnd = 649268, XrefRangeStart = 649247, XrefRangeEnd = 649247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_get_isPropagationStopped_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_set_isPropagationStopped_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060018E8 RID: 6376 RVA: 0x00075FA0 File Offset: 0x000741A0
		[CallerCount(35)]
		[CachedScanResults(RefRangeStart = 649268, RefRangeEnd = 649303, XrefRangeStart = 649268, XrefRangeEnd = 649268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopPropagation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_StopPropagation_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x060018E9 RID: 6377 RVA: 0x00075FE4 File Offset: 0x000741E4
		// (set) Token: 0x060018EA RID: 6378 RVA: 0x00076034 File Offset: 0x00074234
		public unsafe bool isImmediatePropagationStopped
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 649303, RefRangeEnd = 649304, XrefRangeStart = 649303, XrefRangeEnd = 649303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_get_isImmediatePropagationStopped_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_set_isImmediatePropagationStopped_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060018EB RID: 6379 RVA: 0x00076088 File Offset: 0x00074288
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 649304, RefRangeEnd = 649309, XrefRangeStart = 649304, XrefRangeEnd = 649304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopImmediatePropagation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_StopImmediatePropagation_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x060018EC RID: 6380 RVA: 0x000760CC File Offset: 0x000742CC
		// (set) Token: 0x060018ED RID: 6381 RVA: 0x0007611C File Offset: 0x0007431C
		public unsafe bool isDefaultPrevented
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 649309, RefRangeEnd = 649310, XrefRangeStart = 649309, XrefRangeEnd = 649309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_get_isDefaultPrevented_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_set_isDefaultPrevented_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060018EE RID: 6382 RVA: 0x00076170 File Offset: 0x00074370
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 649310, RefRangeEnd = 649315, XrefRangeStart = 649310, XrefRangeEnd = 649310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PreventDefault()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_PreventDefault_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x060018EF RID: 6383 RVA: 0x000761B4 File Offset: 0x000743B4
		// (set) Token: 0x060018F0 RID: 6384 RVA: 0x00076204 File Offset: 0x00074404
		public unsafe PropagationPhase propagationPhase
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_get_propagationPhase_Public_get_PropagationPhase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 167219, RefRangeEnd = 167223, XrefRangeStart = 167219, XrefRangeEnd = 167223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_set_propagationPhase_Internal_set_Void_PropagationPhase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x060018F1 RID: 6385 RVA: 0x00076258 File Offset: 0x00074458
		// (set) Token: 0x060018F2 RID: 6386 RVA: 0x000762BC File Offset: 0x000744BC
		public unsafe virtual IEventHandler currentTarget
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 649315, RefRangeEnd = 649320, XrefRangeStart = 649315, XrefRangeEnd = 649315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventBase.NativeMethodInfoPtr_get_currentTarget_Public_Virtual_New_get_IEventHandler_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEventHandler>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 649325, RefRangeEnd = 649327, XrefRangeStart = 649320, XrefRangeEnd = 649325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventBase.NativeMethodInfoPtr_set_currentTarget_Internal_Virtual_New_set_Void_IEventHandler_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x060018F3 RID: 6387 RVA: 0x00076320 File Offset: 0x00074520
		// (set) Token: 0x060018F4 RID: 6388 RVA: 0x00076370 File Offset: 0x00074570
		public unsafe bool dispatch
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_get_dispatch_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_set_dispatch_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060018F5 RID: 6389 RVA: 0x000763C4 File Offset: 0x000745C4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 649333, RefRangeEnd = 649335, XrefRangeStart = 649327, XrefRangeEnd = 649333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MarkReceivedByDispatcher()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_MarkReceivedByDispatcher_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x060018F6 RID: 6390 RVA: 0x00076408 File Offset: 0x00074608
		// (set) Token: 0x060018F7 RID: 6391 RVA: 0x00076458 File Offset: 0x00074658
		public unsafe bool dispatched
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_get_dispatched_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_set_dispatched_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x060018F8 RID: 6392 RVA: 0x000764AC File Offset: 0x000746AC
		// (set) Token: 0x060018F9 RID: 6393 RVA: 0x000764FC File Offset: 0x000746FC
		public unsafe bool processed
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 649335, RefRangeEnd = 649336, XrefRangeStart = 649335, XrefRangeEnd = 649335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_get_processed_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_set_processed_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x060018FA RID: 6394 RVA: 0x00076550 File Offset: 0x00074750
		// (set) Token: 0x060018FB RID: 6395 RVA: 0x000765A0 File Offset: 0x000747A0
		public unsafe bool processedByFocusController
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 649336, RefRangeEnd = 649340, XrefRangeStart = 649336, XrefRangeEnd = 649336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_get_processedByFocusController_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 649340, RefRangeEnd = 649342, XrefRangeStart = 649340, XrefRangeEnd = 649340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_set_processedByFocusController_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x060018FC RID: 6396 RVA: 0x000765F4 File Offset: 0x000747F4
		// (set) Token: 0x060018FD RID: 6397 RVA: 0x00076644 File Offset: 0x00074844
		public unsafe bool stopDispatch
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 649342, RefRangeEnd = 649344, XrefRangeStart = 649342, XrefRangeEnd = 649342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_get_stopDispatch_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_set_stopDispatch_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x060018FE RID: 6398 RVA: 0x00076698 File Offset: 0x00074898
		// (set) Token: 0x060018FF RID: 6399 RVA: 0x000766E8 File Offset: 0x000748E8
		public unsafe bool propagateToIMGUI
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_get_propagateToIMGUI_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 649344, RefRangeEnd = 649347, XrefRangeStart = 649344, XrefRangeEnd = 649344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_set_propagateToIMGUI_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06001900 RID: 6400 RVA: 0x0007673C File Offset: 0x0007493C
		// (set) Token: 0x06001901 RID: 6401 RVA: 0x0007678C File Offset: 0x0007498C
		public unsafe bool imguiEventIsValid
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_get_imguiEventIsValid_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_set_imguiEventIsValid_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06001902 RID: 6402 RVA: 0x000767E0 File Offset: 0x000749E0
		// (set) Token: 0x06001903 RID: 6403 RVA: 0x00076838 File Offset: 0x00074A38
		public unsafe Event imguiEvent
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 649347, RefRangeEnd = 649368, XrefRangeStart = 649347, XrefRangeEnd = 649347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_get_imguiEvent_Public_get_Event_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Event>(intPtr3) : null;
			}
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 649373, RefRangeEnd = 649380, XrefRangeStart = 649368, XrefRangeEnd = 649373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_set_imguiEvent_Protected_set_Void_Event_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06001904 RID: 6404 RVA: 0x00076894 File Offset: 0x00074A94
		// (set) Token: 0x06001905 RID: 6405 RVA: 0x000768E4 File Offset: 0x00074AE4
		public unsafe Vector2 originalMousePosition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_get_originalMousePosition_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_set_originalMousePosition_Private_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001906 RID: 6406 RVA: 0x00076938 File Offset: 0x00074B38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 649381, RefRangeEnd = 649382, XrefRangeStart = 649380, XrefRangeEnd = 649381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventBase.NativeMethodInfoPtr_Init_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001907 RID: 6407 RVA: 0x00076988 File Offset: 0x00074B88
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 649398, RefRangeEnd = 649400, XrefRangeStart = 649382, XrefRangeEnd = 649398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LocalInit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_LocalInit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001908 RID: 6408 RVA: 0x000769CC File Offset: 0x00074BCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 649411, RefRangeEnd = 649412, XrefRangeStart = 649400, XrefRangeEnd = 649411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventBase()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventBase>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06001909 RID: 6409 RVA: 0x00076A18 File Offset: 0x00074C18
		// (set) Token: 0x0600190A RID: 6410 RVA: 0x00076A68 File Offset: 0x00074C68
		public unsafe bool pooled
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 649412, RefRangeEnd = 649413, XrefRangeStart = 649412, XrefRangeEnd = 649412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_get_pooled_Protected_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 649413, RefRangeEnd = 649415, XrefRangeStart = 649413, XrefRangeEnd = 649413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase.NativeMethodInfoPtr_set_pooled_Protected_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600190B RID: 6411 RVA: 0x00076ABC File Offset: 0x00074CBC
		[CallerCount(0)]
		public unsafe virtual void Acquire()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventBase.NativeMethodInfoPtr_Acquire_Internal_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600190C RID: 6412 RVA: 0x00076B0C File Offset: 0x00074D0C
		[CallerCount(0)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventBase.NativeMethodInfoPtr_Dispose_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600190D RID: 6413 RVA: 0x00076B5C File Offset: 0x00074D5C
		// Note: this type is marked as 'beforefieldinit'.
		static EventBase()
		{
			Il2CppClassPointerStore<EventBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "EventBase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventBase>.NativeClassPtr);
			EventBase.NativeFieldInfoPtr_s_LastTypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventBase>.NativeClassPtr, "s_LastTypeId");
			EventBase.NativeFieldInfoPtr_s_NextEventId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventBase>.NativeClassPtr, "s_NextEventId");
			EventBase.NativeFieldInfoPtr_field_Private_Int64_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventBase>.NativeClassPtr, "<timestamp>k__BackingField");
			EventBase.NativeFieldInfoPtr_field_Private_UInt64_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventBase>.NativeClassPtr, "<eventId>k__BackingField");
			EventBase.NativeFieldInfoPtr_field_Private_UInt64_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventBase>.NativeClassPtr, "<triggerEventId>k__BackingField");
			EventBase.NativeFieldInfoPtr_field_Private_EventPropagation_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventBase>.NativeClassPtr, "<propagation>k__BackingField");
			EventBase.NativeFieldInfoPtr_m_Path = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventBase>.NativeClassPtr, "m_Path");
			EventBase.NativeFieldInfoPtr_field_Private_LifeCycleStatus_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventBase>.NativeClassPtr, "<lifeCycleStatus>k__BackingField");
			EventBase.NativeFieldInfoPtr_field_Private_IEventHandler_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventBase>.NativeClassPtr, "<leafTarget>k__BackingField");
			EventBase.NativeFieldInfoPtr_m_Target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventBase>.NativeClassPtr, "m_Target");
			EventBase.NativeFieldInfoPtr_field_Private_List_1_IEventHandler_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventBase>.NativeClassPtr, "<skipElements>k__BackingField");
			EventBase.NativeFieldInfoPtr_field_Private_PropagationPhase_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventBase>.NativeClassPtr, "<propagationPhase>k__BackingField");
			EventBase.NativeFieldInfoPtr_m_CurrentTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventBase>.NativeClassPtr, "m_CurrentTarget");
			EventBase.NativeFieldInfoPtr_m_ImguiEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventBase>.NativeClassPtr, "m_ImguiEvent");
			EventBase.NativeFieldInfoPtr_field_Private_Vector2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventBase>.NativeClassPtr, "<originalMousePosition>k__BackingField");
			EventBase.NativeMethodInfoPtr_RegisterEventType_Protected_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666103);
			EventBase.NativeMethodInfoPtr_get_eventTypeId_Public_Virtual_New_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666104);
			EventBase.NativeMethodInfoPtr_get_timestamp_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666105);
			EventBase.NativeMethodInfoPtr_set_timestamp_Private_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666106);
			EventBase.NativeMethodInfoPtr_get_eventId_Internal_get_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666107);
			EventBase.NativeMethodInfoPtr_set_eventId_Private_set_Void_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666108);
			EventBase.NativeMethodInfoPtr_set_triggerEventId_Private_set_Void_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666109);
			EventBase.NativeMethodInfoPtr_SetTriggerEventId_Internal_Void_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666110);
			EventBase.NativeMethodInfoPtr_get_propagation_Internal_get_EventPropagation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666111);
			EventBase.NativeMethodInfoPtr_set_propagation_Internal_set_Void_EventPropagation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666112);
			EventBase.NativeMethodInfoPtr_get_path_Internal_get_PropagationPaths_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666113);
			EventBase.NativeMethodInfoPtr_set_path_Internal_set_Void_PropagationPaths_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666114);
			EventBase.NativeMethodInfoPtr_get_lifeCycleStatus_Private_get_LifeCycleStatus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666115);
			EventBase.NativeMethodInfoPtr_set_lifeCycleStatus_Private_set_Void_LifeCycleStatus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666116);
			EventBase.NativeMethodInfoPtr_PreDispatch_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666117);
			EventBase.NativeMethodInfoPtr_PreDispatch_FamOrAssem_Virtual_New_Void_IPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666118);
			EventBase.NativeMethodInfoPtr_PostDispatch_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666119);
			EventBase.NativeMethodInfoPtr_PostDispatch_FamOrAssem_Virtual_New_Void_IPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666120);
			EventBase.NativeMethodInfoPtr_get_bubbles_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666121);
			EventBase.NativeMethodInfoPtr_get_tricklesDown_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666122);
			EventBase.NativeMethodInfoPtr_get_skipDisabledElements_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666123);
			EventBase.NativeMethodInfoPtr_set_skipDisabledElements_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666124);
			EventBase.NativeMethodInfoPtr_get_ignoreCompositeRoots_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666125);
			EventBase.NativeMethodInfoPtr_set_ignoreCompositeRoots_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666126);
			EventBase.NativeMethodInfoPtr_get_leafTarget_Internal_get_IEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666127);
			EventBase.NativeMethodInfoPtr_set_leafTarget_Private_set_Void_IEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666128);
			EventBase.NativeMethodInfoPtr_get_target_Public_get_IEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666129);
			EventBase.NativeMethodInfoPtr_set_target_Public_set_Void_IEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666130);
			EventBase.NativeMethodInfoPtr_get_skipElements_Internal_get_List_1_IEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666131);
			EventBase.NativeMethodInfoPtr_Skip_Internal_Boolean_IEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666132);
			EventBase.NativeMethodInfoPtr_get_isPropagationStopped_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666133);
			EventBase.NativeMethodInfoPtr_set_isPropagationStopped_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666134);
			EventBase.NativeMethodInfoPtr_StopPropagation_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666135);
			EventBase.NativeMethodInfoPtr_get_isImmediatePropagationStopped_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666136);
			EventBase.NativeMethodInfoPtr_set_isImmediatePropagationStopped_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666137);
			EventBase.NativeMethodInfoPtr_StopImmediatePropagation_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666138);
			EventBase.NativeMethodInfoPtr_get_isDefaultPrevented_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666139);
			EventBase.NativeMethodInfoPtr_set_isDefaultPrevented_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666140);
			EventBase.NativeMethodInfoPtr_PreventDefault_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666141);
			EventBase.NativeMethodInfoPtr_get_propagationPhase_Public_get_PropagationPhase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666142);
			EventBase.NativeMethodInfoPtr_set_propagationPhase_Internal_set_Void_PropagationPhase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666143);
			EventBase.NativeMethodInfoPtr_get_currentTarget_Public_Virtual_New_get_IEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666144);
			EventBase.NativeMethodInfoPtr_set_currentTarget_Internal_Virtual_New_set_Void_IEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666145);
			EventBase.NativeMethodInfoPtr_get_dispatch_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666146);
			EventBase.NativeMethodInfoPtr_set_dispatch_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666147);
			EventBase.NativeMethodInfoPtr_MarkReceivedByDispatcher_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666148);
			EventBase.NativeMethodInfoPtr_get_dispatched_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666149);
			EventBase.NativeMethodInfoPtr_set_dispatched_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666150);
			EventBase.NativeMethodInfoPtr_get_processed_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666151);
			EventBase.NativeMethodInfoPtr_set_processed_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666152);
			EventBase.NativeMethodInfoPtr_get_processedByFocusController_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666153);
			EventBase.NativeMethodInfoPtr_set_processedByFocusController_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666154);
			EventBase.NativeMethodInfoPtr_get_stopDispatch_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666155);
			EventBase.NativeMethodInfoPtr_set_stopDispatch_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666156);
			EventBase.NativeMethodInfoPtr_get_propagateToIMGUI_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666157);
			EventBase.NativeMethodInfoPtr_set_propagateToIMGUI_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666158);
			EventBase.NativeMethodInfoPtr_get_imguiEventIsValid_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666159);
			EventBase.NativeMethodInfoPtr_set_imguiEventIsValid_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666160);
			EventBase.NativeMethodInfoPtr_get_imguiEvent_Public_get_Event_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666161);
			EventBase.NativeMethodInfoPtr_set_imguiEvent_Protected_set_Void_Event_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666162);
			EventBase.NativeMethodInfoPtr_get_originalMousePosition_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666163);
			EventBase.NativeMethodInfoPtr_set_originalMousePosition_Private_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666164);
			EventBase.NativeMethodInfoPtr_Init_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666165);
			EventBase.NativeMethodInfoPtr_LocalInit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666166);
			EventBase.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666167);
			EventBase.NativeMethodInfoPtr_get_pooled_Protected_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666168);
			EventBase.NativeMethodInfoPtr_set_pooled_Protected_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666169);
			EventBase.NativeMethodInfoPtr_Acquire_Internal_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666170);
			EventBase.NativeMethodInfoPtr_Dispose_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase>.NativeClassPtr, 100666171);
		}

		// Token: 0x0600190E RID: 6414 RVA: 0x000022B4 File Offset: 0x000004B4
		public EventBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x0600190F RID: 6415 RVA: 0x0007721C File Offset: 0x0007541C
		// (set) Token: 0x06001910 RID: 6416 RVA: 0x0007723A File Offset: 0x0007543A
		public unsafe static long s_LastTypeId
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(EventBase.NativeFieldInfoPtr_s_LastTypeId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EventBase.NativeFieldInfoPtr_s_LastTypeId, (void*)(&value));
			}
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x06001911 RID: 6417 RVA: 0x0007724C File Offset: 0x0007544C
		// (set) Token: 0x06001912 RID: 6418 RVA: 0x0007726A File Offset: 0x0007546A
		public unsafe static ulong s_NextEventId
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(EventBase.NativeFieldInfoPtr_s_NextEventId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EventBase.NativeFieldInfoPtr_s_NextEventId, (void*)(&value));
			}
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x06001913 RID: 6419 RVA: 0x0007727C File Offset: 0x0007547C
		// (set) Token: 0x06001914 RID: 6420 RVA: 0x000772A4 File Offset: 0x000754A4
		public unsafe long field_Private_Int64_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventBase.NativeFieldInfoPtr_field_Private_Int64_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventBase.NativeFieldInfoPtr_field_Private_Int64_0)) = value;
			}
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x06001915 RID: 6421 RVA: 0x000772C8 File Offset: 0x000754C8
		// (set) Token: 0x06001916 RID: 6422 RVA: 0x000772F0 File Offset: 0x000754F0
		public unsafe ulong field_Private_UInt64_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventBase.NativeFieldInfoPtr_field_Private_UInt64_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventBase.NativeFieldInfoPtr_field_Private_UInt64_0)) = value;
			}
		}

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x06001917 RID: 6423 RVA: 0x00077314 File Offset: 0x00075514
		// (set) Token: 0x06001918 RID: 6424 RVA: 0x0007733C File Offset: 0x0007553C
		public unsafe ulong field_Private_UInt64_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventBase.NativeFieldInfoPtr_field_Private_UInt64_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventBase.NativeFieldInfoPtr_field_Private_UInt64_1)) = value;
			}
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06001919 RID: 6425 RVA: 0x00077360 File Offset: 0x00075560
		// (set) Token: 0x0600191A RID: 6426 RVA: 0x00077388 File Offset: 0x00075588
		public unsafe EventBase.EventPropagation field_Private_EventPropagation_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventBase.NativeFieldInfoPtr_field_Private_EventPropagation_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventBase.NativeFieldInfoPtr_field_Private_EventPropagation_0)) = value;
			}
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x0600191B RID: 6427 RVA: 0x000773AC File Offset: 0x000755AC
		// (set) Token: 0x0600191C RID: 6428 RVA: 0x000773E0 File Offset: 0x000755E0
		public unsafe PropagationPaths m_Path
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventBase.NativeFieldInfoPtr_m_Path);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropagationPaths>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventBase.NativeFieldInfoPtr_m_Path), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x0600191D RID: 6429 RVA: 0x00077408 File Offset: 0x00075608
		// (set) Token: 0x0600191E RID: 6430 RVA: 0x00077430 File Offset: 0x00075630
		public unsafe EventBase.LifeCycleStatus field_Private_LifeCycleStatus_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventBase.NativeFieldInfoPtr_field_Private_LifeCycleStatus_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventBase.NativeFieldInfoPtr_field_Private_LifeCycleStatus_0)) = value;
			}
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x0600191F RID: 6431 RVA: 0x00077454 File Offset: 0x00075654
		// (set) Token: 0x06001920 RID: 6432 RVA: 0x00077488 File Offset: 0x00075688
		public unsafe IEventHandler field_Private_IEventHandler_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventBase.NativeFieldInfoPtr_field_Private_IEventHandler_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventBase.NativeFieldInfoPtr_field_Private_IEventHandler_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06001921 RID: 6433 RVA: 0x000774B0 File Offset: 0x000756B0
		// (set) Token: 0x06001922 RID: 6434 RVA: 0x000774E4 File Offset: 0x000756E4
		public unsafe IEventHandler m_Target
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventBase.NativeFieldInfoPtr_m_Target);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventBase.NativeFieldInfoPtr_m_Target), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x06001923 RID: 6435 RVA: 0x0007750C File Offset: 0x0007570C
		// (set) Token: 0x06001924 RID: 6436 RVA: 0x00077540 File Offset: 0x00075740
		public unsafe List<IEventHandler> field_Private_List_1_IEventHandler_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventBase.NativeFieldInfoPtr_field_Private_List_1_IEventHandler_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IEventHandler>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventBase.NativeFieldInfoPtr_field_Private_List_1_IEventHandler_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x06001925 RID: 6437 RVA: 0x00077568 File Offset: 0x00075768
		// (set) Token: 0x06001926 RID: 6438 RVA: 0x00077590 File Offset: 0x00075790
		public unsafe PropagationPhase field_Private_PropagationPhase_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventBase.NativeFieldInfoPtr_field_Private_PropagationPhase_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventBase.NativeFieldInfoPtr_field_Private_PropagationPhase_0)) = value;
			}
		}

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x06001927 RID: 6439 RVA: 0x000775B4 File Offset: 0x000757B4
		// (set) Token: 0x06001928 RID: 6440 RVA: 0x000775E8 File Offset: 0x000757E8
		public unsafe IEventHandler m_CurrentTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventBase.NativeFieldInfoPtr_m_CurrentTarget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventBase.NativeFieldInfoPtr_m_CurrentTarget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x06001929 RID: 6441 RVA: 0x00077610 File Offset: 0x00075810
		// (set) Token: 0x0600192A RID: 6442 RVA: 0x00077644 File Offset: 0x00075844
		public unsafe Event m_ImguiEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventBase.NativeFieldInfoPtr_m_ImguiEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Event>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventBase.NativeFieldInfoPtr_m_ImguiEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x0600192B RID: 6443 RVA: 0x0007766C File Offset: 0x0007586C
		// (set) Token: 0x0600192C RID: 6444 RVA: 0x00077694 File Offset: 0x00075894
		public unsafe Vector2 field_Private_Vector2_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventBase.NativeFieldInfoPtr_field_Private_Vector2_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventBase.NativeFieldInfoPtr_field_Private_Vector2_0)) = value;
			}
		}

		// Token: 0x040010E1 RID: 4321
		private static readonly IntPtr NativeFieldInfoPtr_s_LastTypeId;

		// Token: 0x040010E2 RID: 4322
		private static readonly IntPtr NativeFieldInfoPtr_s_NextEventId;

		// Token: 0x040010E3 RID: 4323
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int64_0;

		// Token: 0x040010E4 RID: 4324
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_UInt64_0;

		// Token: 0x040010E5 RID: 4325
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_UInt64_1;

		// Token: 0x040010E6 RID: 4326
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_EventPropagation_0;

		// Token: 0x040010E7 RID: 4327
		private static readonly IntPtr NativeFieldInfoPtr_m_Path;

		// Token: 0x040010E8 RID: 4328
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_LifeCycleStatus_0;

		// Token: 0x040010E9 RID: 4329
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IEventHandler_0;

		// Token: 0x040010EA RID: 4330
		private static readonly IntPtr NativeFieldInfoPtr_m_Target;

		// Token: 0x040010EB RID: 4331
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_List_1_IEventHandler_0;

		// Token: 0x040010EC RID: 4332
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_PropagationPhase_0;

		// Token: 0x040010ED RID: 4333
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentTarget;

		// Token: 0x040010EE RID: 4334
		private static readonly IntPtr NativeFieldInfoPtr_m_ImguiEvent;

		// Token: 0x040010EF RID: 4335
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_0;

		// Token: 0x040010F0 RID: 4336
		private static readonly IntPtr NativeMethodInfoPtr_RegisterEventType_Protected_Static_Int64_0;

		// Token: 0x040010F1 RID: 4337
		private static readonly IntPtr NativeMethodInfoPtr_get_eventTypeId_Public_Virtual_New_get_Int64_0;

		// Token: 0x040010F2 RID: 4338
		private static readonly IntPtr NativeMethodInfoPtr_get_timestamp_Public_get_Int64_0;

		// Token: 0x040010F3 RID: 4339
		private static readonly IntPtr NativeMethodInfoPtr_set_timestamp_Private_set_Void_Int64_0;

		// Token: 0x040010F4 RID: 4340
		private static readonly IntPtr NativeMethodInfoPtr_get_eventId_Internal_get_UInt64_0;

		// Token: 0x040010F5 RID: 4341
		private static readonly IntPtr NativeMethodInfoPtr_set_eventId_Private_set_Void_UInt64_0;

		// Token: 0x040010F6 RID: 4342
		private static readonly IntPtr NativeMethodInfoPtr_set_triggerEventId_Private_set_Void_UInt64_0;

		// Token: 0x040010F7 RID: 4343
		private static readonly IntPtr NativeMethodInfoPtr_SetTriggerEventId_Internal_Void_UInt64_0;

		// Token: 0x040010F8 RID: 4344
		private static readonly IntPtr NativeMethodInfoPtr_get_propagation_Internal_get_EventPropagation_0;

		// Token: 0x040010F9 RID: 4345
		private static readonly IntPtr NativeMethodInfoPtr_set_propagation_Internal_set_Void_EventPropagation_0;

		// Token: 0x040010FA RID: 4346
		private static readonly IntPtr NativeMethodInfoPtr_get_path_Internal_get_PropagationPaths_0;

		// Token: 0x040010FB RID: 4347
		private static readonly IntPtr NativeMethodInfoPtr_set_path_Internal_set_Void_PropagationPaths_0;

		// Token: 0x040010FC RID: 4348
		private static readonly IntPtr NativeMethodInfoPtr_get_lifeCycleStatus_Private_get_LifeCycleStatus_0;

		// Token: 0x040010FD RID: 4349
		private static readonly IntPtr NativeMethodInfoPtr_set_lifeCycleStatus_Private_set_Void_LifeCycleStatus_0;

		// Token: 0x040010FE RID: 4350
		private static readonly IntPtr NativeMethodInfoPtr_PreDispatch_Protected_Virtual_New_Void_0;

		// Token: 0x040010FF RID: 4351
		private static readonly IntPtr NativeMethodInfoPtr_PreDispatch_FamOrAssem_Virtual_New_Void_IPanel_0;

		// Token: 0x04001100 RID: 4352
		private static readonly IntPtr NativeMethodInfoPtr_PostDispatch_Protected_Virtual_New_Void_0;

		// Token: 0x04001101 RID: 4353
		private static readonly IntPtr NativeMethodInfoPtr_PostDispatch_FamOrAssem_Virtual_New_Void_IPanel_0;

		// Token: 0x04001102 RID: 4354
		private static readonly IntPtr NativeMethodInfoPtr_get_bubbles_Public_get_Boolean_0;

		// Token: 0x04001103 RID: 4355
		private static readonly IntPtr NativeMethodInfoPtr_get_tricklesDown_Public_get_Boolean_0;

		// Token: 0x04001104 RID: 4356
		private static readonly IntPtr NativeMethodInfoPtr_get_skipDisabledElements_Internal_get_Boolean_0;

		// Token: 0x04001105 RID: 4357
		private static readonly IntPtr NativeMethodInfoPtr_set_skipDisabledElements_Internal_set_Void_Boolean_0;

		// Token: 0x04001106 RID: 4358
		private static readonly IntPtr NativeMethodInfoPtr_get_ignoreCompositeRoots_Internal_get_Boolean_0;

		// Token: 0x04001107 RID: 4359
		private static readonly IntPtr NativeMethodInfoPtr_set_ignoreCompositeRoots_Internal_set_Void_Boolean_0;

		// Token: 0x04001108 RID: 4360
		private static readonly IntPtr NativeMethodInfoPtr_get_leafTarget_Internal_get_IEventHandler_0;

		// Token: 0x04001109 RID: 4361
		private static readonly IntPtr NativeMethodInfoPtr_set_leafTarget_Private_set_Void_IEventHandler_0;

		// Token: 0x0400110A RID: 4362
		private static readonly IntPtr NativeMethodInfoPtr_get_target_Public_get_IEventHandler_0;

		// Token: 0x0400110B RID: 4363
		private static readonly IntPtr NativeMethodInfoPtr_set_target_Public_set_Void_IEventHandler_0;

		// Token: 0x0400110C RID: 4364
		private static readonly IntPtr NativeMethodInfoPtr_get_skipElements_Internal_get_List_1_IEventHandler_0;

		// Token: 0x0400110D RID: 4365
		private static readonly IntPtr NativeMethodInfoPtr_Skip_Internal_Boolean_IEventHandler_0;

		// Token: 0x0400110E RID: 4366
		private static readonly IntPtr NativeMethodInfoPtr_get_isPropagationStopped_Public_get_Boolean_0;

		// Token: 0x0400110F RID: 4367
		private static readonly IntPtr NativeMethodInfoPtr_set_isPropagationStopped_Private_set_Void_Boolean_0;

		// Token: 0x04001110 RID: 4368
		private static readonly IntPtr NativeMethodInfoPtr_StopPropagation_Public_Void_0;

		// Token: 0x04001111 RID: 4369
		private static readonly IntPtr NativeMethodInfoPtr_get_isImmediatePropagationStopped_Public_get_Boolean_0;

		// Token: 0x04001112 RID: 4370
		private static readonly IntPtr NativeMethodInfoPtr_set_isImmediatePropagationStopped_Private_set_Void_Boolean_0;

		// Token: 0x04001113 RID: 4371
		private static readonly IntPtr NativeMethodInfoPtr_StopImmediatePropagation_Public_Void_0;

		// Token: 0x04001114 RID: 4372
		private static readonly IntPtr NativeMethodInfoPtr_get_isDefaultPrevented_Public_get_Boolean_0;

		// Token: 0x04001115 RID: 4373
		private static readonly IntPtr NativeMethodInfoPtr_set_isDefaultPrevented_Private_set_Void_Boolean_0;

		// Token: 0x04001116 RID: 4374
		private static readonly IntPtr NativeMethodInfoPtr_PreventDefault_Public_Void_0;

		// Token: 0x04001117 RID: 4375
		private static readonly IntPtr NativeMethodInfoPtr_get_propagationPhase_Public_get_PropagationPhase_0;

		// Token: 0x04001118 RID: 4376
		private static readonly IntPtr NativeMethodInfoPtr_set_propagationPhase_Internal_set_Void_PropagationPhase_0;

		// Token: 0x04001119 RID: 4377
		private static readonly IntPtr NativeMethodInfoPtr_get_currentTarget_Public_Virtual_New_get_IEventHandler_0;

		// Token: 0x0400111A RID: 4378
		private static readonly IntPtr NativeMethodInfoPtr_set_currentTarget_Internal_Virtual_New_set_Void_IEventHandler_0;

		// Token: 0x0400111B RID: 4379
		private static readonly IntPtr NativeMethodInfoPtr_get_dispatch_Public_get_Boolean_0;

		// Token: 0x0400111C RID: 4380
		private static readonly IntPtr NativeMethodInfoPtr_set_dispatch_Internal_set_Void_Boolean_0;

		// Token: 0x0400111D RID: 4381
		private static readonly IntPtr NativeMethodInfoPtr_MarkReceivedByDispatcher_Internal_Void_0;

		// Token: 0x0400111E RID: 4382
		private static readonly IntPtr NativeMethodInfoPtr_get_dispatched_Private_get_Boolean_0;

		// Token: 0x0400111F RID: 4383
		private static readonly IntPtr NativeMethodInfoPtr_set_dispatched_Private_set_Void_Boolean_0;

		// Token: 0x04001120 RID: 4384
		private static readonly IntPtr NativeMethodInfoPtr_get_processed_Internal_get_Boolean_0;

		// Token: 0x04001121 RID: 4385
		private static readonly IntPtr NativeMethodInfoPtr_set_processed_Private_set_Void_Boolean_0;

		// Token: 0x04001122 RID: 4386
		private static readonly IntPtr NativeMethodInfoPtr_get_processedByFocusController_Internal_get_Boolean_0;

		// Token: 0x04001123 RID: 4387
		private static readonly IntPtr NativeMethodInfoPtr_set_processedByFocusController_Internal_set_Void_Boolean_0;

		// Token: 0x04001124 RID: 4388
		private static readonly IntPtr NativeMethodInfoPtr_get_stopDispatch_Internal_get_Boolean_0;

		// Token: 0x04001125 RID: 4389
		private static readonly IntPtr NativeMethodInfoPtr_set_stopDispatch_Internal_set_Void_Boolean_0;

		// Token: 0x04001126 RID: 4390
		private static readonly IntPtr NativeMethodInfoPtr_get_propagateToIMGUI_Internal_get_Boolean_0;

		// Token: 0x04001127 RID: 4391
		private static readonly IntPtr NativeMethodInfoPtr_set_propagateToIMGUI_Internal_set_Void_Boolean_0;

		// Token: 0x04001128 RID: 4392
		private static readonly IntPtr NativeMethodInfoPtr_get_imguiEventIsValid_Private_get_Boolean_0;

		// Token: 0x04001129 RID: 4393
		private static readonly IntPtr NativeMethodInfoPtr_set_imguiEventIsValid_Private_set_Void_Boolean_0;

		// Token: 0x0400112A RID: 4394
		private static readonly IntPtr NativeMethodInfoPtr_get_imguiEvent_Public_get_Event_0;

		// Token: 0x0400112B RID: 4395
		private static readonly IntPtr NativeMethodInfoPtr_set_imguiEvent_Protected_set_Void_Event_0;

		// Token: 0x0400112C RID: 4396
		private static readonly IntPtr NativeMethodInfoPtr_get_originalMousePosition_Public_get_Vector2_0;

		// Token: 0x0400112D RID: 4397
		private static readonly IntPtr NativeMethodInfoPtr_set_originalMousePosition_Private_set_Void_Vector2_0;

		// Token: 0x0400112E RID: 4398
		private static readonly IntPtr NativeMethodInfoPtr_Init_Protected_Virtual_New_Void_0;

		// Token: 0x0400112F RID: 4399
		private static readonly IntPtr NativeMethodInfoPtr_LocalInit_Private_Void_0;

		// Token: 0x04001130 RID: 4400
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04001131 RID: 4401
		private static readonly IntPtr NativeMethodInfoPtr_get_pooled_Protected_get_Boolean_0;

		// Token: 0x04001132 RID: 4402
		private static readonly IntPtr NativeMethodInfoPtr_set_pooled_Protected_set_Void_Boolean_0;

		// Token: 0x04001133 RID: 4403
		private static readonly IntPtr NativeMethodInfoPtr_Acquire_Internal_Abstract_Virtual_New_Void_0;

		// Token: 0x04001134 RID: 4404
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x020001D1 RID: 465
		[Flags]
		public enum EventPropagation
		{
			// Token: 0x04001136 RID: 4406
			None = 0,
			// Token: 0x04001137 RID: 4407
			Bubbles = 1,
			// Token: 0x04001138 RID: 4408
			TricklesDown = 2,
			// Token: 0x04001139 RID: 4409
			Cancellable = 4,
			// Token: 0x0400113A RID: 4410
			SkipDisabledElements = 8,
			// Token: 0x0400113B RID: 4411
			IgnoreCompositeRoots = 16
		}

		// Token: 0x020001D2 RID: 466
		[Flags]
		public enum LifeCycleStatus
		{
			// Token: 0x0400113D RID: 4413
			None = 0,
			// Token: 0x0400113E RID: 4414
			PropagationStopped = 1,
			// Token: 0x0400113F RID: 4415
			ImmediatePropagationStopped = 2,
			// Token: 0x04001140 RID: 4416
			DefaultPrevented = 4,
			// Token: 0x04001141 RID: 4417
			Dispatching = 8,
			// Token: 0x04001142 RID: 4418
			Pooled = 16,
			// Token: 0x04001143 RID: 4419
			IMGUIEventIsValid = 32,
			// Token: 0x04001144 RID: 4420
			StopDispatch = 64,
			// Token: 0x04001145 RID: 4421
			PropagateToIMGUI = 128,
			// Token: 0x04001146 RID: 4422
			Dispatched = 512,
			// Token: 0x04001147 RID: 4423
			Processed = 1024,
			// Token: 0x04001148 RID: 4424
			ProcessedByFocusController = 2048
		}
	}
}
