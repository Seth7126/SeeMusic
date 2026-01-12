using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020000F4 RID: 244
	public class MousePositionDebug : Object
	{
		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000B94 RID: 2964 RVA: 0x0003708C File Offset: 0x0003528C
		public unsafe static MousePositionDebug instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931011, XrefRangeEnd = 931019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MousePositionDebug.NativeMethodInfoPtr_get_instance_Public_Static_get_MousePositionDebug_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MousePositionDebug>(intPtr3) : null;
			}
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x000370D4 File Offset: 0x000352D4
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Build()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MousePositionDebug.NativeMethodInfoPtr_Build_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x00037118 File Offset: 0x00035318
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Cleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MousePositionDebug.NativeMethodInfoPtr_Cleanup_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x0003715C File Offset: 0x0003535C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931019, XrefRangeEnd = 931020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 GetMousePosition(float ScreenHeight, bool sceneView)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ScreenHeight;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sceneView;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MousePositionDebug.NativeMethodInfoPtr_GetMousePosition_Public_Vector2_Single_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x000371D4 File Offset: 0x000353D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 GetInputMousePosition()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MousePositionDebug.NativeMethodInfoPtr_GetInputMousePosition_Private_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x00037224 File Offset: 0x00035424
		[CallerCount(49)]
		[CachedScanResults(RefRangeStart = 931022, RefRangeEnd = 931071, XrefRangeStart = 931020, XrefRangeEnd = 931022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 GetMouseClickPosition(float ScreenHeight)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ScreenHeight;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MousePositionDebug.NativeMethodInfoPtr_GetMouseClickPosition_Public_Vector2_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x00037288 File Offset: 0x00035488
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MousePositionDebug()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MousePositionDebug>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MousePositionDebug.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x000372D4 File Offset: 0x000354D4
		// Note: this type is marked as 'beforefieldinit'.
		static MousePositionDebug()
		{
			Il2CppClassPointerStore<MousePositionDebug>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "MousePositionDebug");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MousePositionDebug>.NativeClassPtr);
			MousePositionDebug.NativeFieldInfoPtr_s_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MousePositionDebug>.NativeClassPtr, "s_Instance");
			MousePositionDebug.NativeMethodInfoPtr_get_instance_Public_Static_get_MousePositionDebug_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MousePositionDebug>.NativeClassPtr, 100664476);
			MousePositionDebug.NativeMethodInfoPtr_Build_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MousePositionDebug>.NativeClassPtr, 100664477);
			MousePositionDebug.NativeMethodInfoPtr_Cleanup_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MousePositionDebug>.NativeClassPtr, 100664478);
			MousePositionDebug.NativeMethodInfoPtr_GetMousePosition_Public_Vector2_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MousePositionDebug>.NativeClassPtr, 100664479);
			MousePositionDebug.NativeMethodInfoPtr_GetInputMousePosition_Private_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MousePositionDebug>.NativeClassPtr, 100664480);
			MousePositionDebug.NativeMethodInfoPtr_GetMouseClickPosition_Public_Vector2_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MousePositionDebug>.NativeClassPtr, 100664481);
			MousePositionDebug.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MousePositionDebug>.NativeClassPtr, 100664482);
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public MousePositionDebug(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000B9D RID: 2973 RVA: 0x000373A4 File Offset: 0x000355A4
		// (set) Token: 0x06000B9E RID: 2974 RVA: 0x000373CF File Offset: 0x000355CF
		public unsafe static MousePositionDebug s_Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MousePositionDebug.NativeFieldInfoPtr_s_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MousePositionDebug>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MousePositionDebug.NativeFieldInfoPtr_s_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400084F RID: 2127
		private static readonly IntPtr NativeFieldInfoPtr_s_Instance;

		// Token: 0x04000850 RID: 2128
		private static readonly IntPtr NativeMethodInfoPtr_get_instance_Public_Static_get_MousePositionDebug_0;

		// Token: 0x04000851 RID: 2129
		private static readonly IntPtr NativeMethodInfoPtr_Build_Public_Void_0;

		// Token: 0x04000852 RID: 2130
		private static readonly IntPtr NativeMethodInfoPtr_Cleanup_Public_Void_0;

		// Token: 0x04000853 RID: 2131
		private static readonly IntPtr NativeMethodInfoPtr_GetMousePosition_Public_Vector2_Single_Boolean_0;

		// Token: 0x04000854 RID: 2132
		private static readonly IntPtr NativeMethodInfoPtr_GetInputMousePosition_Private_Vector2_0;

		// Token: 0x04000855 RID: 2133
		private static readonly IntPtr NativeMethodInfoPtr_GetMouseClickPosition_Public_Vector2_Single_0;

		// Token: 0x04000856 RID: 2134
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
