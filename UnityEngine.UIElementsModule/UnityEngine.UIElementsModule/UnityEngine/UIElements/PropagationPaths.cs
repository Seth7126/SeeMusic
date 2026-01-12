using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x0200022A RID: 554
	public class PropagationPaths : Object
	{
		// Token: 0x06001C34 RID: 7220 RVA: 0x00086314 File Offset: 0x00084514
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652069, XrefRangeEnd = 652088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PropagationPaths()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PropagationPaths>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropagationPaths.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C35 RID: 7221 RVA: 0x00086360 File Offset: 0x00084560
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 652102, RefRangeEnd = 652103, XrefRangeStart = 652088, XrefRangeEnd = 652102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PropagationPaths Copy(PropagationPaths paths)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(paths);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropagationPaths.NativeMethodInfoPtr_Copy_Internal_Static_PropagationPaths_PropagationPaths_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropagationPaths>(intPtr3) : null;
			}
		}

		// Token: 0x06001C36 RID: 7222 RVA: 0x000863C0 File Offset: 0x000845C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 652123, RefRangeEnd = 652124, XrefRangeStart = 652103, XrefRangeEnd = 652123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PropagationPaths Build(VisualElement elem, EventBase evt, PropagationPaths.Type pathTypesRequested)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elem);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(evt);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pathTypesRequested;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropagationPaths.NativeMethodInfoPtr_Build_Public_Static_PropagationPaths_VisualElement_EventBase_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropagationPaths>(intPtr3) : null;
		}

		// Token: 0x06001C37 RID: 7223 RVA: 0x0008644C File Offset: 0x0008464C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 652147, RefRangeEnd = 652148, XrefRangeStart = 652124, XrefRangeEnd = 652147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Release()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropagationPaths.NativeMethodInfoPtr_Release_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C38 RID: 7224 RVA: 0x00086490 File Offset: 0x00084690
		// Note: this type is marked as 'beforefieldinit'.
		static PropagationPaths()
		{
			Il2CppClassPointerStore<PropagationPaths>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "PropagationPaths");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PropagationPaths>.NativeClassPtr);
			PropagationPaths.NativeFieldInfoPtr_s_Pool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PropagationPaths>.NativeClassPtr, "s_Pool");
			PropagationPaths.NativeFieldInfoPtr_trickleDownPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PropagationPaths>.NativeClassPtr, "trickleDownPath");
			PropagationPaths.NativeFieldInfoPtr_targetElements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PropagationPaths>.NativeClassPtr, "targetElements");
			PropagationPaths.NativeFieldInfoPtr_bubbleUpPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PropagationPaths>.NativeClassPtr, "bubbleUpPath");
			PropagationPaths.NativeFieldInfoPtr_k_DefaultPropagationDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PropagationPaths>.NativeClassPtr, "k_DefaultPropagationDepth");
			PropagationPaths.NativeFieldInfoPtr_k_DefaultTargetCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PropagationPaths>.NativeClassPtr, "k_DefaultTargetCount");
			PropagationPaths.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropagationPaths>.NativeClassPtr, 100666608);
			PropagationPaths.NativeMethodInfoPtr_Copy_Internal_Static_PropagationPaths_PropagationPaths_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropagationPaths>.NativeClassPtr, 100666609);
			PropagationPaths.NativeMethodInfoPtr_Build_Public_Static_PropagationPaths_VisualElement_EventBase_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropagationPaths>.NativeClassPtr, 100666610);
			PropagationPaths.NativeMethodInfoPtr_Release_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropagationPaths>.NativeClassPtr, 100666611);
		}

		// Token: 0x06001C39 RID: 7225 RVA: 0x000022B4 File Offset: 0x000004B4
		public PropagationPaths(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06001C3A RID: 7226 RVA: 0x00086588 File Offset: 0x00084788
		// (set) Token: 0x06001C3B RID: 7227 RVA: 0x000865B3 File Offset: 0x000847B3
		public unsafe static ObjectPool<PropagationPaths> s_Pool
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PropagationPaths.NativeFieldInfoPtr_s_Pool, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPool<PropagationPaths>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PropagationPaths.NativeFieldInfoPtr_s_Pool, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x06001C3C RID: 7228 RVA: 0x000865C8 File Offset: 0x000847C8
		// (set) Token: 0x06001C3D RID: 7229 RVA: 0x000865FC File Offset: 0x000847FC
		public unsafe List<VisualElement> trickleDownPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropagationPaths.NativeFieldInfoPtr_trickleDownPath);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<VisualElement>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropagationPaths.NativeFieldInfoPtr_trickleDownPath), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06001C3E RID: 7230 RVA: 0x00086624 File Offset: 0x00084824
		// (set) Token: 0x06001C3F RID: 7231 RVA: 0x00086658 File Offset: 0x00084858
		public unsafe List<VisualElement> targetElements
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropagationPaths.NativeFieldInfoPtr_targetElements);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<VisualElement>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropagationPaths.NativeFieldInfoPtr_targetElements), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x06001C40 RID: 7232 RVA: 0x00086680 File Offset: 0x00084880
		// (set) Token: 0x06001C41 RID: 7233 RVA: 0x000866B4 File Offset: 0x000848B4
		public unsafe List<VisualElement> bubbleUpPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropagationPaths.NativeFieldInfoPtr_bubbleUpPath);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<VisualElement>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropagationPaths.NativeFieldInfoPtr_bubbleUpPath), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x06001C42 RID: 7234 RVA: 0x000866DC File Offset: 0x000848DC
		// (set) Token: 0x06001C43 RID: 7235 RVA: 0x000866FA File Offset: 0x000848FA
		public unsafe static int k_DefaultPropagationDepth
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(PropagationPaths.NativeFieldInfoPtr_k_DefaultPropagationDepth, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PropagationPaths.NativeFieldInfoPtr_k_DefaultPropagationDepth, (void*)(&value));
			}
		}

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x06001C44 RID: 7236 RVA: 0x0008670C File Offset: 0x0008490C
		// (set) Token: 0x06001C45 RID: 7237 RVA: 0x0008672A File Offset: 0x0008492A
		public unsafe static int k_DefaultTargetCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(PropagationPaths.NativeFieldInfoPtr_k_DefaultTargetCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PropagationPaths.NativeFieldInfoPtr_k_DefaultTargetCount, (void*)(&value));
			}
		}

		// Token: 0x04001376 RID: 4982
		private static readonly IntPtr NativeFieldInfoPtr_s_Pool;

		// Token: 0x04001377 RID: 4983
		private static readonly IntPtr NativeFieldInfoPtr_trickleDownPath;

		// Token: 0x04001378 RID: 4984
		private static readonly IntPtr NativeFieldInfoPtr_targetElements;

		// Token: 0x04001379 RID: 4985
		private static readonly IntPtr NativeFieldInfoPtr_bubbleUpPath;

		// Token: 0x0400137A RID: 4986
		private static readonly IntPtr NativeFieldInfoPtr_k_DefaultPropagationDepth;

		// Token: 0x0400137B RID: 4987
		private static readonly IntPtr NativeFieldInfoPtr_k_DefaultTargetCount;

		// Token: 0x0400137C RID: 4988
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400137D RID: 4989
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Internal_Static_PropagationPaths_PropagationPaths_0;

		// Token: 0x0400137E RID: 4990
		private static readonly IntPtr NativeMethodInfoPtr_Build_Public_Static_PropagationPaths_VisualElement_EventBase_Type_0;

		// Token: 0x0400137F RID: 4991
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Void_0;

		// Token: 0x0200022B RID: 555
		[Flags]
		public enum Type
		{
			// Token: 0x04001381 RID: 4993
			None = 0,
			// Token: 0x04001382 RID: 4994
			TrickleDown = 1,
			// Token: 0x04001383 RID: 4995
			BubbleUp = 2
		}
	}
}
