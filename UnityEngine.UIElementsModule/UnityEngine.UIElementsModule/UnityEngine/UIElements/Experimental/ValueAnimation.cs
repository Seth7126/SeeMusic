using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.Experimental
{
	// Token: 0x0200037D RID: 893
	public sealed class ValueAnimation<T> : Object
	{
		// Token: 0x17000F39 RID: 3897
		// (get) Token: 0x0600303B RID: 12347 RVA: 0x000E26B4 File Offset: 0x000E08B4
		// (set) Token: 0x0600303C RID: 12348 RVA: 0x000E2704 File Offset: 0x000E0904
		public unsafe int durationMs
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 623728, RefRangeEnd = 623783, XrefRangeStart = 623728, XrefRangeEnd = 623783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_get_durationMs_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_set_durationMs_Public_Virtual_Final_New_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F3A RID: 3898
		// (get) Token: 0x0600303D RID: 12349 RVA: 0x000E2758 File Offset: 0x000E0958
		// (set) Token: 0x0600303E RID: 12350 RVA: 0x000E27B0 File Offset: 0x000E09B0
		public unsafe Func<float, float> easingCurve
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_get_easingCurve_Public_get_Func_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_set_easingCurve_Public_set_Void_Func_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F3B RID: 3899
		// (get) Token: 0x0600303F RID: 12351 RVA: 0x000E280C File Offset: 0x000E0A0C
		// (set) Token: 0x06003040 RID: 12352 RVA: 0x000E285C File Offset: 0x000E0A5C
		public unsafe bool isRunning
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_get_isRunning_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_set_isRunning_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F3C RID: 3900
		// (get) Token: 0x06003041 RID: 12353 RVA: 0x000E28B0 File Offset: 0x000E0AB0
		// (set) Token: 0x06003042 RID: 12354 RVA: 0x000E2908 File Offset: 0x000E0B08
		public unsafe Action onAnimationCompleted
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_get_onAnimationCompleted_Public_get_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_set_onAnimationCompleted_Public_set_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F3D RID: 3901
		// (get) Token: 0x06003043 RID: 12355 RVA: 0x000E2964 File Offset: 0x000E0B64
		// (set) Token: 0x06003044 RID: 12356 RVA: 0x000E29B4 File Offset: 0x000E0BB4
		public unsafe bool autoRecycle
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_get_autoRecycle_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_set_autoRecycle_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F3E RID: 3902
		// (get) Token: 0x06003045 RID: 12357 RVA: 0x000E2A08 File Offset: 0x000E0C08
		// (set) Token: 0x06003046 RID: 12358 RVA: 0x000E2A58 File Offset: 0x000E0C58
		public unsafe bool recycled
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_get_recycled_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_set_recycled_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F3F RID: 3903
		// (get) Token: 0x06003047 RID: 12359 RVA: 0x000E2AAC File Offset: 0x000E0CAC
		// (set) Token: 0x06003048 RID: 12360 RVA: 0x000E2B04 File Offset: 0x000E0D04
		public unsafe VisualElement owner
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_get_owner_Private_get_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_set_owner_Private_set_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F40 RID: 3904
		// (get) Token: 0x06003049 RID: 12361 RVA: 0x000E2B60 File Offset: 0x000E0D60
		// (set) Token: 0x0600304A RID: 12362 RVA: 0x000E2BB8 File Offset: 0x000E0DB8
		public unsafe Action<VisualElement, T> valueUpdated
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_get_valueUpdated_Public_get_Action_2_VisualElement_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action<VisualElement, T>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_set_valueUpdated_Public_set_Void_Action_2_VisualElement_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F41 RID: 3905
		// (get) Token: 0x0600304B RID: 12363 RVA: 0x000E2C14 File Offset: 0x000E0E14
		// (set) Token: 0x0600304C RID: 12364 RVA: 0x000E2C6C File Offset: 0x000E0E6C
		public unsafe Func<VisualElement, T> initialValue
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_get_initialValue_Public_get_Func_2_VisualElement_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<VisualElement, T>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_set_initialValue_Public_set_Void_Func_2_VisualElement_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F42 RID: 3906
		// (get) Token: 0x0600304D RID: 12365 RVA: 0x000E2CC8 File Offset: 0x000E0EC8
		// (set) Token: 0x0600304E RID: 12366 RVA: 0x000E2D20 File Offset: 0x000E0F20
		public unsafe Func<T, T, float, T> interpolator
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_get_interpolator_Public_get_Func_4_T_T_Single_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<T, T, float, T>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_set_interpolator_Public_set_Void_Func_4_T_T_Single_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F43 RID: 3907
		// (get) Token: 0x0600304F RID: 12367 RVA: 0x000E2D7C File Offset: 0x000E0F7C
		// (set) Token: 0x06003050 RID: 12368 RVA: 0x000E2DCC File Offset: 0x000E0FCC
		public unsafe T from
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_get_from_Public_get_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676834, XrefRangeEnd = 676840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = value;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref value;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_set_from_Public_set_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				}
			}
		}

		// Token: 0x17000F44 RID: 3908
		// (get) Token: 0x06003051 RID: 12369 RVA: 0x000E2E64 File Offset: 0x000E1064
		// (set) Token: 0x06003052 RID: 12370 RVA: 0x000E2EB4 File Offset: 0x000E10B4
		public unsafe T to
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_get_to_Public_get_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = value;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref value;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_set_to_Public_set_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				}
			}
		}

		// Token: 0x06003053 RID: 12371 RVA: 0x000E2F4C File Offset: 0x000E114C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676840, XrefRangeEnd = 676841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueAnimation()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003054 RID: 12372 RVA: 0x000E2F98 File Offset: 0x000E1198
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676841, XrefRangeEnd = 676845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_Start_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003055 RID: 12373 RVA: 0x000E2FDC File Offset: 0x000E11DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 676845, RefRangeEnd = 676847, XrefRangeStart = 676845, XrefRangeEnd = 676845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Stop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_Stop_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003056 RID: 12374 RVA: 0x000E3020 File Offset: 0x000E1220
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 676847, RefRangeEnd = 676849, XrefRangeStart = 676847, XrefRangeEnd = 676847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Recycle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_Recycle_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003057 RID: 12375 RVA: 0x000E3064 File Offset: 0x000E1264
		[CallerCount(0)]
		public unsafe void UnityEngine_UIElements_Experimental_IValueAnimationUpdate_Tick(long currentTimeMs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref currentTimeMs;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_UnityEngine_UIElements_Experimental_IValueAnimationUpdate_Tick_Private_Virtual_Final_New_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003058 RID: 12376 RVA: 0x000E30B8 File Offset: 0x000E12B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676849, XrefRangeEnd = 676863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDefaultValues()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_SetDefaultValues_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003059 RID: 12377 RVA: 0x000E30FC File Offset: 0x000E12FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676863, XrefRangeEnd = 676864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Unregister()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_Unregister_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600305A RID: 12378 RVA: 0x000E3140 File Offset: 0x000E1340
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676864, XrefRangeEnd = 676865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Register()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_Register_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600305B RID: 12379 RVA: 0x000E3184 File Offset: 0x000E1384
		[CallerCount(0)]
		public unsafe void SetOwner(VisualElement e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_SetOwner_Internal_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600305C RID: 12380 RVA: 0x000E31E0 File Offset: 0x000E13E0
		[CallerCount(0)]
		public unsafe void CheckNotRecycled()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_CheckNotRecycled_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600305D RID: 12381 RVA: 0x000E3224 File Offset: 0x000E1424
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 676878, RefRangeEnd = 676880, XrefRangeStart = 676865, XrefRangeEnd = 676878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ValueAnimation<T> Create(VisualElement e, Func<T, T, float, T> interpolator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(interpolator);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_Create_Public_Static_ValueAnimation_1_T_VisualElement_Func_4_T_T_Single_T_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ValueAnimation<T>>(intPtr3) : null;
		}

		// Token: 0x0600305E RID: 12382 RVA: 0x000E329C File Offset: 0x000E149C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676880, RefRangeEnd = 676881, XrefRangeStart = 676880, XrefRangeEnd = 676880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueAnimation<T> KeepAlive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueAnimation<T>.NativeMethodInfoPtr_KeepAlive_Public_ValueAnimation_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ValueAnimation<T>>(intPtr3) : null;
		}

		// Token: 0x0600305F RID: 12383 RVA: 0x000E32F4 File Offset: 0x000E14F4
		// Note: this type is marked as 'beforefieldinit'.
		static ValueAnimation()
		{
			Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.Experimental", "ValueAnimation`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr);
			ValueAnimation<T>.NativeFieldInfoPtr_m_StartTimeMs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, "m_StartTimeMs");
			ValueAnimation<T>.NativeFieldInfoPtr_m_DurationMs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, "m_DurationMs");
			ValueAnimation<T>.NativeFieldInfoPtr_field_Private_Func_2_Single_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, "<easingCurve>k__BackingField");
			ValueAnimation<T>.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, "<isRunning>k__BackingField");
			ValueAnimation<T>.NativeFieldInfoPtr_field_Private_Action_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, "<onAnimationCompleted>k__BackingField");
			ValueAnimation<T>.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, "<autoRecycle>k__BackingField");
			ValueAnimation<T>.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, "<recycled>k__BackingField");
			ValueAnimation<T>.NativeFieldInfoPtr_sObjectPool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, "sObjectPool");
			ValueAnimation<T>.NativeFieldInfoPtr_field_Private_VisualElement_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, "<owner>k__BackingField");
			ValueAnimation<T>.NativeFieldInfoPtr_field_Private_Action_2_VisualElement_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, "<valueUpdated>k__BackingField");
			ValueAnimation<T>.NativeFieldInfoPtr_field_Private_Func_2_VisualElement_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, "<initialValue>k__BackingField");
			ValueAnimation<T>.NativeFieldInfoPtr_field_Private_Func_4_T_T_Single_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, "<interpolator>k__BackingField");
			ValueAnimation<T>.NativeFieldInfoPtr__from = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, "_from");
			ValueAnimation<T>.NativeFieldInfoPtr_fromValueSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, "fromValueSet");
			ValueAnimation<T>.NativeFieldInfoPtr_field_Private_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, "<to>k__BackingField");
			ValueAnimation<T>.NativeMethodInfoPtr_get_durationMs_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668756);
			ValueAnimation<T>.NativeMethodInfoPtr_set_durationMs_Public_Virtual_Final_New_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668757);
			ValueAnimation<T>.NativeMethodInfoPtr_get_easingCurve_Public_get_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668758);
			ValueAnimation<T>.NativeMethodInfoPtr_set_easingCurve_Public_set_Void_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668759);
			ValueAnimation<T>.NativeMethodInfoPtr_get_isRunning_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668760);
			ValueAnimation<T>.NativeMethodInfoPtr_set_isRunning_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668761);
			ValueAnimation<T>.NativeMethodInfoPtr_get_onAnimationCompleted_Public_get_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668762);
			ValueAnimation<T>.NativeMethodInfoPtr_set_onAnimationCompleted_Public_set_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668763);
			ValueAnimation<T>.NativeMethodInfoPtr_get_autoRecycle_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668764);
			ValueAnimation<T>.NativeMethodInfoPtr_set_autoRecycle_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668765);
			ValueAnimation<T>.NativeMethodInfoPtr_get_recycled_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668766);
			ValueAnimation<T>.NativeMethodInfoPtr_set_recycled_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668767);
			ValueAnimation<T>.NativeMethodInfoPtr_get_owner_Private_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668768);
			ValueAnimation<T>.NativeMethodInfoPtr_set_owner_Private_set_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668769);
			ValueAnimation<T>.NativeMethodInfoPtr_get_valueUpdated_Public_get_Action_2_VisualElement_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668770);
			ValueAnimation<T>.NativeMethodInfoPtr_set_valueUpdated_Public_set_Void_Action_2_VisualElement_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668771);
			ValueAnimation<T>.NativeMethodInfoPtr_get_initialValue_Public_get_Func_2_VisualElement_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668772);
			ValueAnimation<T>.NativeMethodInfoPtr_set_initialValue_Public_set_Void_Func_2_VisualElement_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668773);
			ValueAnimation<T>.NativeMethodInfoPtr_get_interpolator_Public_get_Func_4_T_T_Single_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668774);
			ValueAnimation<T>.NativeMethodInfoPtr_set_interpolator_Public_set_Void_Func_4_T_T_Single_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668775);
			ValueAnimation<T>.NativeMethodInfoPtr_get_from_Public_get_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668776);
			ValueAnimation<T>.NativeMethodInfoPtr_set_from_Public_set_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668777);
			ValueAnimation<T>.NativeMethodInfoPtr_get_to_Public_get_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668778);
			ValueAnimation<T>.NativeMethodInfoPtr_set_to_Public_set_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668779);
			ValueAnimation<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668780);
			ValueAnimation<T>.NativeMethodInfoPtr_Start_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668781);
			ValueAnimation<T>.NativeMethodInfoPtr_Stop_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668782);
			ValueAnimation<T>.NativeMethodInfoPtr_Recycle_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668783);
			ValueAnimation<T>.NativeMethodInfoPtr_UnityEngine_UIElements_Experimental_IValueAnimationUpdate_Tick_Private_Virtual_Final_New_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668784);
			ValueAnimation<T>.NativeMethodInfoPtr_SetDefaultValues_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668785);
			ValueAnimation<T>.NativeMethodInfoPtr_Unregister_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668786);
			ValueAnimation<T>.NativeMethodInfoPtr_Register_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668787);
			ValueAnimation<T>.NativeMethodInfoPtr_SetOwner_Internal_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668788);
			ValueAnimation<T>.NativeMethodInfoPtr_CheckNotRecycled_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668789);
			ValueAnimation<T>.NativeMethodInfoPtr_Create_Public_Static_ValueAnimation_1_T_VisualElement_Func_4_T_T_Single_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668790);
			ValueAnimation<T>.NativeMethodInfoPtr_KeepAlive_Public_ValueAnimation_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueAnimation<T>>.NativeClassPtr, 100668791);
		}

		// Token: 0x06003060 RID: 12384 RVA: 0x000022B4 File Offset: 0x000004B4
		public ValueAnimation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000F2A RID: 3882
		// (get) Token: 0x06003061 RID: 12385 RVA: 0x000E375C File Offset: 0x000E195C
		// (set) Token: 0x06003062 RID: 12386 RVA: 0x000E3784 File Offset: 0x000E1984
		public unsafe long m_StartTimeMs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAnimation<T>.NativeFieldInfoPtr_m_StartTimeMs);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAnimation<T>.NativeFieldInfoPtr_m_StartTimeMs)) = value;
			}
		}

		// Token: 0x17000F2B RID: 3883
		// (get) Token: 0x06003063 RID: 12387 RVA: 0x000E37A8 File Offset: 0x000E19A8
		// (set) Token: 0x06003064 RID: 12388 RVA: 0x000E37D0 File Offset: 0x000E19D0
		public unsafe int m_DurationMs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAnimation<T>.NativeFieldInfoPtr_m_DurationMs);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAnimation<T>.NativeFieldInfoPtr_m_DurationMs)) = value;
			}
		}

		// Token: 0x17000F2C RID: 3884
		// (get) Token: 0x06003065 RID: 12389 RVA: 0x000E37F4 File Offset: 0x000E19F4
		// (set) Token: 0x06003066 RID: 12390 RVA: 0x000E3828 File Offset: 0x000E1A28
		public unsafe Func<float, float> field_Private_Func_2_Single_Single_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAnimation<T>.NativeFieldInfoPtr_field_Private_Func_2_Single_Single_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAnimation<T>.NativeFieldInfoPtr_field_Private_Func_2_Single_Single_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F2D RID: 3885
		// (get) Token: 0x06003067 RID: 12391 RVA: 0x000E3850 File Offset: 0x000E1A50
		// (set) Token: 0x06003068 RID: 12392 RVA: 0x000E3878 File Offset: 0x000E1A78
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAnimation<T>.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAnimation<T>.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000F2E RID: 3886
		// (get) Token: 0x06003069 RID: 12393 RVA: 0x000E389C File Offset: 0x000E1A9C
		// (set) Token: 0x0600306A RID: 12394 RVA: 0x000E38D0 File Offset: 0x000E1AD0
		public unsafe Action field_Private_Action_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAnimation<T>.NativeFieldInfoPtr_field_Private_Action_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAnimation<T>.NativeFieldInfoPtr_field_Private_Action_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F2F RID: 3887
		// (get) Token: 0x0600306B RID: 12395 RVA: 0x000E38F8 File Offset: 0x000E1AF8
		// (set) Token: 0x0600306C RID: 12396 RVA: 0x000E3920 File Offset: 0x000E1B20
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAnimation<T>.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAnimation<T>.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x17000F30 RID: 3888
		// (get) Token: 0x0600306D RID: 12397 RVA: 0x000E3944 File Offset: 0x000E1B44
		// (set) Token: 0x0600306E RID: 12398 RVA: 0x000E396C File Offset: 0x000E1B6C
		public unsafe bool field_Private_Boolean_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAnimation<T>.NativeFieldInfoPtr_field_Private_Boolean_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAnimation<T>.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
			}
		}

		// Token: 0x17000F31 RID: 3889
		// (get) Token: 0x0600306F RID: 12399 RVA: 0x000E3990 File Offset: 0x000E1B90
		// (set) Token: 0x06003070 RID: 12400 RVA: 0x000E39BB File Offset: 0x000E1BBB
		public unsafe static ObjectPool<ValueAnimation<T>> sObjectPool
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ValueAnimation<T>.NativeFieldInfoPtr_sObjectPool, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPool<ValueAnimation<T>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ValueAnimation<T>.NativeFieldInfoPtr_sObjectPool, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F32 RID: 3890
		// (get) Token: 0x06003071 RID: 12401 RVA: 0x000E39D0 File Offset: 0x000E1BD0
		// (set) Token: 0x06003072 RID: 12402 RVA: 0x000E3A04 File Offset: 0x000E1C04
		public unsafe VisualElement field_Private_VisualElement_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAnimation<T>.NativeFieldInfoPtr_field_Private_VisualElement_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAnimation<T>.NativeFieldInfoPtr_field_Private_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F33 RID: 3891
		// (get) Token: 0x06003073 RID: 12403 RVA: 0x000E3A2C File Offset: 0x000E1C2C
		// (set) Token: 0x06003074 RID: 12404 RVA: 0x000E3A60 File Offset: 0x000E1C60
		public unsafe Action<VisualElement, T> field_Private_Action_2_VisualElement_T_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAnimation<T>.NativeFieldInfoPtr_field_Private_Action_2_VisualElement_T_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<VisualElement, T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAnimation<T>.NativeFieldInfoPtr_field_Private_Action_2_VisualElement_T_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F34 RID: 3892
		// (get) Token: 0x06003075 RID: 12405 RVA: 0x000E3A88 File Offset: 0x000E1C88
		// (set) Token: 0x06003076 RID: 12406 RVA: 0x000E3ABC File Offset: 0x000E1CBC
		public unsafe Func<VisualElement, T> field_Private_Func_2_VisualElement_T_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAnimation<T>.NativeFieldInfoPtr_field_Private_Func_2_VisualElement_T_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<VisualElement, T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAnimation<T>.NativeFieldInfoPtr_field_Private_Func_2_VisualElement_T_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F35 RID: 3893
		// (get) Token: 0x06003077 RID: 12407 RVA: 0x000E3AE4 File Offset: 0x000E1CE4
		// (set) Token: 0x06003078 RID: 12408 RVA: 0x000E3B18 File Offset: 0x000E1D18
		public unsafe Func<T, T, float, T> field_Private_Func_4_T_T_Single_T_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAnimation<T>.NativeFieldInfoPtr_field_Private_Func_4_T_T_Single_T_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, T, float, T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAnimation<T>.NativeFieldInfoPtr_field_Private_Func_4_T_T_Single_T_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F36 RID: 3894
		// (get) Token: 0x06003079 RID: 12409 RVA: 0x000E3B40 File Offset: 0x000E1D40
		// (set) Token: 0x0600307A RID: 12410 RVA: 0x000E3B6C File Offset: 0x000E1D6C
		public unsafe T _from
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAnimation<T>.NativeFieldInfoPtr__from);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAnimation<T>.NativeFieldInfoPtr__from);
				Type typeFromHandle = typeof(T);
				if (!typeFromHandle.IsValueType)
				{
					if (!string.Equals(typeFromHandle.FullName, "System.String"))
					{
						IntPtr intPtr4;
						IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
						if (intPtr3 != 0)
						{
							intPtr4 = intPtr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
							{
								IntPtr intPtr5 = intPtr3;
								cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
								return;
							}
						}
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
					}
					else
					{
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
					}
				}
				else
				{
					*intPtr2 = value;
				}
			}
		}

		// Token: 0x17000F37 RID: 3895
		// (get) Token: 0x0600307B RID: 12411 RVA: 0x000E3C28 File Offset: 0x000E1E28
		// (set) Token: 0x0600307C RID: 12412 RVA: 0x000E3C50 File Offset: 0x000E1E50
		public unsafe bool fromValueSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAnimation<T>.NativeFieldInfoPtr_fromValueSet);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAnimation<T>.NativeFieldInfoPtr_fromValueSet)) = value;
			}
		}

		// Token: 0x17000F38 RID: 3896
		// (get) Token: 0x0600307D RID: 12413 RVA: 0x000E3C74 File Offset: 0x000E1E74
		// (set) Token: 0x0600307E RID: 12414 RVA: 0x000E3CA0 File Offset: 0x000E1EA0
		public unsafe T field_Private_T_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAnimation<T>.NativeFieldInfoPtr_field_Private_T_0);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueAnimation<T>.NativeFieldInfoPtr_field_Private_T_0);
				Type typeFromHandle = typeof(T);
				if (!typeFromHandle.IsValueType)
				{
					if (!string.Equals(typeFromHandle.FullName, "System.String"))
					{
						IntPtr intPtr4;
						IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
						if (intPtr3 != 0)
						{
							intPtr4 = intPtr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
							{
								IntPtr intPtr5 = intPtr3;
								cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
								return;
							}
						}
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
					}
					else
					{
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
					}
				}
				else
				{
					*intPtr2 = value;
				}
			}
		}

		// Token: 0x04002265 RID: 8805
		private static readonly IntPtr NativeFieldInfoPtr_m_StartTimeMs;

		// Token: 0x04002266 RID: 8806
		private static readonly IntPtr NativeFieldInfoPtr_m_DurationMs;

		// Token: 0x04002267 RID: 8807
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Func_2_Single_Single_0;

		// Token: 0x04002268 RID: 8808
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04002269 RID: 8809
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Action_0;

		// Token: 0x0400226A RID: 8810
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x0400226B RID: 8811
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

		// Token: 0x0400226C RID: 8812
		private static readonly IntPtr NativeFieldInfoPtr_sObjectPool;

		// Token: 0x0400226D RID: 8813
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_VisualElement_0;

		// Token: 0x0400226E RID: 8814
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Action_2_VisualElement_T_0;

		// Token: 0x0400226F RID: 8815
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Func_2_VisualElement_T_0;

		// Token: 0x04002270 RID: 8816
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Func_4_T_T_Single_T_0;

		// Token: 0x04002271 RID: 8817
		private static readonly IntPtr NativeFieldInfoPtr__from;

		// Token: 0x04002272 RID: 8818
		private static readonly IntPtr NativeFieldInfoPtr_fromValueSet;

		// Token: 0x04002273 RID: 8819
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_T_0;

		// Token: 0x04002274 RID: 8820
		private static readonly IntPtr NativeMethodInfoPtr_get_durationMs_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x04002275 RID: 8821
		private static readonly IntPtr NativeMethodInfoPtr_set_durationMs_Public_Virtual_Final_New_set_Void_Int32_0;

		// Token: 0x04002276 RID: 8822
		private static readonly IntPtr NativeMethodInfoPtr_get_easingCurve_Public_get_Func_2_Single_Single_0;

		// Token: 0x04002277 RID: 8823
		private static readonly IntPtr NativeMethodInfoPtr_set_easingCurve_Public_set_Void_Func_2_Single_Single_0;

		// Token: 0x04002278 RID: 8824
		private static readonly IntPtr NativeMethodInfoPtr_get_isRunning_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04002279 RID: 8825
		private static readonly IntPtr NativeMethodInfoPtr_set_isRunning_Private_set_Void_Boolean_0;

		// Token: 0x0400227A RID: 8826
		private static readonly IntPtr NativeMethodInfoPtr_get_onAnimationCompleted_Public_get_Action_0;

		// Token: 0x0400227B RID: 8827
		private static readonly IntPtr NativeMethodInfoPtr_set_onAnimationCompleted_Public_set_Void_Action_0;

		// Token: 0x0400227C RID: 8828
		private static readonly IntPtr NativeMethodInfoPtr_get_autoRecycle_Public_get_Boolean_0;

		// Token: 0x0400227D RID: 8829
		private static readonly IntPtr NativeMethodInfoPtr_set_autoRecycle_Public_set_Void_Boolean_0;

		// Token: 0x0400227E RID: 8830
		private static readonly IntPtr NativeMethodInfoPtr_get_recycled_Private_get_Boolean_0;

		// Token: 0x0400227F RID: 8831
		private static readonly IntPtr NativeMethodInfoPtr_set_recycled_Private_set_Void_Boolean_0;

		// Token: 0x04002280 RID: 8832
		private static readonly IntPtr NativeMethodInfoPtr_get_owner_Private_get_VisualElement_0;

		// Token: 0x04002281 RID: 8833
		private static readonly IntPtr NativeMethodInfoPtr_set_owner_Private_set_Void_VisualElement_0;

		// Token: 0x04002282 RID: 8834
		private static readonly IntPtr NativeMethodInfoPtr_get_valueUpdated_Public_get_Action_2_VisualElement_T_0;

		// Token: 0x04002283 RID: 8835
		private static readonly IntPtr NativeMethodInfoPtr_set_valueUpdated_Public_set_Void_Action_2_VisualElement_T_0;

		// Token: 0x04002284 RID: 8836
		private static readonly IntPtr NativeMethodInfoPtr_get_initialValue_Public_get_Func_2_VisualElement_T_0;

		// Token: 0x04002285 RID: 8837
		private static readonly IntPtr NativeMethodInfoPtr_set_initialValue_Public_set_Void_Func_2_VisualElement_T_0;

		// Token: 0x04002286 RID: 8838
		private static readonly IntPtr NativeMethodInfoPtr_get_interpolator_Public_get_Func_4_T_T_Single_T_0;

		// Token: 0x04002287 RID: 8839
		private static readonly IntPtr NativeMethodInfoPtr_set_interpolator_Public_set_Void_Func_4_T_T_Single_T_0;

		// Token: 0x04002288 RID: 8840
		private static readonly IntPtr NativeMethodInfoPtr_get_from_Public_get_T_0;

		// Token: 0x04002289 RID: 8841
		private static readonly IntPtr NativeMethodInfoPtr_set_from_Public_set_Void_T_0;

		// Token: 0x0400228A RID: 8842
		private static readonly IntPtr NativeMethodInfoPtr_get_to_Public_get_T_0;

		// Token: 0x0400228B RID: 8843
		private static readonly IntPtr NativeMethodInfoPtr_set_to_Public_set_Void_T_0;

		// Token: 0x0400228C RID: 8844
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400228D RID: 8845
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400228E RID: 8846
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400228F RID: 8847
		private static readonly IntPtr NativeMethodInfoPtr_Recycle_Public_Virtual_Final_New_Void_0;

		// Token: 0x04002290 RID: 8848
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_Experimental_IValueAnimationUpdate_Tick_Private_Virtual_Final_New_Void_Int64_0;

		// Token: 0x04002291 RID: 8849
		private static readonly IntPtr NativeMethodInfoPtr_SetDefaultValues_Private_Void_0;

		// Token: 0x04002292 RID: 8850
		private static readonly IntPtr NativeMethodInfoPtr_Unregister_Private_Void_0;

		// Token: 0x04002293 RID: 8851
		private static readonly IntPtr NativeMethodInfoPtr_Register_Private_Void_0;

		// Token: 0x04002294 RID: 8852
		private static readonly IntPtr NativeMethodInfoPtr_SetOwner_Internal_Void_VisualElement_0;

		// Token: 0x04002295 RID: 8853
		private static readonly IntPtr NativeMethodInfoPtr_CheckNotRecycled_Private_Void_0;

		// Token: 0x04002296 RID: 8854
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_ValueAnimation_1_T_VisualElement_Func_4_T_T_Single_T_0;

		// Token: 0x04002297 RID: 8855
		private static readonly IntPtr NativeMethodInfoPtr_KeepAlive_Public_ValueAnimation_1_T_0;
	}
}
