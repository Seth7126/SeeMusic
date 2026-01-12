using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Unity.Profiling;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x02000348 RID: 840
	public class RenderChainCommand : LinkedPoolItem<RenderChainCommand>
	{
		// Token: 0x06002CCF RID: 11471 RVA: 0x000D0E78 File Offset: 0x000CF078
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 670341, RefRangeEnd = 670343, XrefRangeStart = 670327, XrefRangeEnd = 670341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChainCommand.NativeMethodInfoPtr_Reset_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CD0 RID: 11472 RVA: 0x000D0EBC File Offset: 0x000CF0BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 670433, RefRangeEnd = 670434, XrefRangeStart = 670343, XrefRangeEnd = 670433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExecuteNonDrawMesh(DrawParams drawParams, float pixelsPerPoint, ref Exception immediateException)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(drawParams);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixelsPerPoint;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(immediateException);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RenderChainCommand.NativeMethodInfoPtr_ExecuteNonDrawMesh_Internal_Void_DrawParams_Single_byref_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			immediateException = ((intPtr4 == 0) ? null : new Exception(intPtr4));
		}

		// Token: 0x06002CD1 RID: 11473 RVA: 0x000D0F60 File Offset: 0x000CF160
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 670434, XrefRangeEnd = 670455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Blit(Texture source, RenderTexture destination, float depth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChainCommand.NativeMethodInfoPtr_Blit_Private_Void_Texture_RenderTexture_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CD2 RID: 11474 RVA: 0x000D0FE4 File Offset: 0x000CF1E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 670455, XrefRangeEnd = 670479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rect CombineScissorRects(Rect r0, Rect r1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref r0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref r1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChainCommand.NativeMethodInfoPtr_CombineScissorRects_Private_Static_Rect_Rect_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002CD3 RID: 11475 RVA: 0x000D104C File Offset: 0x000CF24C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 670497, RefRangeEnd = 670499, XrefRangeStart = 670479, XrefRangeEnd = 670497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RectInt RectPointsToPixelsAndFlipYAxis(Rect rect, float pixelsPerPoint)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixelsPerPoint;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChainCommand.NativeMethodInfoPtr_RectPointsToPixelsAndFlipYAxis_Private_Static_RectInt_Rect_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002CD4 RID: 11476 RVA: 0x000D10B4 File Offset: 0x000CF2B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 670502, RefRangeEnd = 670503, XrefRangeStart = 670499, XrefRangeEnd = 670502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderChainCommand()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderChainCommand>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChainCommand.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CD5 RID: 11477 RVA: 0x000D1100 File Offset: 0x000CF300
		// Note: this type is marked as 'beforefieldinit'.
		static RenderChainCommand()
		{
			Il2CppClassPointerStore<RenderChainCommand>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "RenderChainCommand");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderChainCommand>.NativeClassPtr);
			RenderChainCommand.NativeFieldInfoPtr_owner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainCommand>.NativeClassPtr, "owner");
			RenderChainCommand.NativeFieldInfoPtr_prev = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainCommand>.NativeClassPtr, "prev");
			RenderChainCommand.NativeFieldInfoPtr_next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainCommand>.NativeClassPtr, "next");
			RenderChainCommand.NativeFieldInfoPtr_closing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainCommand>.NativeClassPtr, "closing");
			RenderChainCommand.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainCommand>.NativeClassPtr, "type");
			RenderChainCommand.NativeFieldInfoPtr_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainCommand>.NativeClassPtr, "state");
			RenderChainCommand.NativeFieldInfoPtr_mesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainCommand>.NativeClassPtr, "mesh");
			RenderChainCommand.NativeFieldInfoPtr_indexOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainCommand>.NativeClassPtr, "indexOffset");
			RenderChainCommand.NativeFieldInfoPtr_indexCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainCommand>.NativeClassPtr, "indexCount");
			RenderChainCommand.NativeFieldInfoPtr_callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainCommand>.NativeClassPtr, "callback");
			RenderChainCommand.NativeFieldInfoPtr_k_ID_MainTex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainCommand>.NativeClassPtr, "k_ID_MainTex");
			RenderChainCommand.NativeFieldInfoPtr_s_ImmediateOverheadMarker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainCommand>.NativeClassPtr, "s_ImmediateOverheadMarker");
			RenderChainCommand.NativeMethodInfoPtr_Reset_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChainCommand>.NativeClassPtr, 100668310);
			RenderChainCommand.NativeMethodInfoPtr_ExecuteNonDrawMesh_Internal_Void_DrawParams_Single_byref_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChainCommand>.NativeClassPtr, 100668311);
			RenderChainCommand.NativeMethodInfoPtr_Blit_Private_Void_Texture_RenderTexture_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChainCommand>.NativeClassPtr, 100668312);
			RenderChainCommand.NativeMethodInfoPtr_CombineScissorRects_Private_Static_Rect_Rect_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChainCommand>.NativeClassPtr, 100668313);
			RenderChainCommand.NativeMethodInfoPtr_RectPointsToPixelsAndFlipYAxis_Private_Static_RectInt_Rect_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChainCommand>.NativeClassPtr, 100668314);
			RenderChainCommand.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChainCommand>.NativeClassPtr, 100668315);
		}

		// Token: 0x06002CD6 RID: 11478 RVA: 0x000D1298 File Offset: 0x000CF498
		public RenderChainCommand(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E14 RID: 3604
		// (get) Token: 0x06002CD7 RID: 11479 RVA: 0x000D12A4 File Offset: 0x000CF4A4
		// (set) Token: 0x06002CD8 RID: 11480 RVA: 0x000D12D8 File Offset: 0x000CF4D8
		public unsafe VisualElement owner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainCommand.NativeFieldInfoPtr_owner);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainCommand.NativeFieldInfoPtr_owner), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E15 RID: 3605
		// (get) Token: 0x06002CD9 RID: 11481 RVA: 0x000D1300 File Offset: 0x000CF500
		// (set) Token: 0x06002CDA RID: 11482 RVA: 0x000D1334 File Offset: 0x000CF534
		public unsafe RenderChainCommand prev
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainCommand.NativeFieldInfoPtr_prev);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderChainCommand>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainCommand.NativeFieldInfoPtr_prev), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E16 RID: 3606
		// (get) Token: 0x06002CDB RID: 11483 RVA: 0x000D135C File Offset: 0x000CF55C
		// (set) Token: 0x06002CDC RID: 11484 RVA: 0x000D1390 File Offset: 0x000CF590
		public unsafe RenderChainCommand next
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainCommand.NativeFieldInfoPtr_next);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderChainCommand>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainCommand.NativeFieldInfoPtr_next), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E17 RID: 3607
		// (get) Token: 0x06002CDD RID: 11485 RVA: 0x000D13B8 File Offset: 0x000CF5B8
		// (set) Token: 0x06002CDE RID: 11486 RVA: 0x000D13E0 File Offset: 0x000CF5E0
		public unsafe bool closing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainCommand.NativeFieldInfoPtr_closing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainCommand.NativeFieldInfoPtr_closing)) = value;
			}
		}

		// Token: 0x17000E18 RID: 3608
		// (get) Token: 0x06002CDF RID: 11487 RVA: 0x000D1404 File Offset: 0x000CF604
		// (set) Token: 0x06002CE0 RID: 11488 RVA: 0x000D142C File Offset: 0x000CF62C
		public unsafe CommandType type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainCommand.NativeFieldInfoPtr_type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainCommand.NativeFieldInfoPtr_type)) = value;
			}
		}

		// Token: 0x17000E19 RID: 3609
		// (get) Token: 0x06002CE1 RID: 11489 RVA: 0x000D1450 File Offset: 0x000CF650
		// (set) Token: 0x06002CE2 RID: 11490 RVA: 0x000D1482 File Offset: 0x000CF682
		public State state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainCommand.NativeFieldInfoPtr_state);
				return new State(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<State>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainCommand.NativeFieldInfoPtr_state), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<State>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000E1A RID: 3610
		// (get) Token: 0x06002CE3 RID: 11491 RVA: 0x000D14B8 File Offset: 0x000CF6B8
		// (set) Token: 0x06002CE4 RID: 11492 RVA: 0x000D14EC File Offset: 0x000CF6EC
		public unsafe MeshHandle mesh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainCommand.NativeFieldInfoPtr_mesh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshHandle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainCommand.NativeFieldInfoPtr_mesh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E1B RID: 3611
		// (get) Token: 0x06002CE5 RID: 11493 RVA: 0x000D1514 File Offset: 0x000CF714
		// (set) Token: 0x06002CE6 RID: 11494 RVA: 0x000D153C File Offset: 0x000CF73C
		public unsafe int indexOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainCommand.NativeFieldInfoPtr_indexOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainCommand.NativeFieldInfoPtr_indexOffset)) = value;
			}
		}

		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x06002CE7 RID: 11495 RVA: 0x000D1560 File Offset: 0x000CF760
		// (set) Token: 0x06002CE8 RID: 11496 RVA: 0x000D1588 File Offset: 0x000CF788
		public unsafe int indexCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainCommand.NativeFieldInfoPtr_indexCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainCommand.NativeFieldInfoPtr_indexCount)) = value;
			}
		}

		// Token: 0x17000E1D RID: 3613
		// (get) Token: 0x06002CE9 RID: 11497 RVA: 0x000D15AC File Offset: 0x000CF7AC
		// (set) Token: 0x06002CEA RID: 11498 RVA: 0x000D15E0 File Offset: 0x000CF7E0
		public unsafe Action callback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainCommand.NativeFieldInfoPtr_callback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainCommand.NativeFieldInfoPtr_callback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E1E RID: 3614
		// (get) Token: 0x06002CEB RID: 11499 RVA: 0x000D1608 File Offset: 0x000CF808
		// (set) Token: 0x06002CEC RID: 11500 RVA: 0x000D1626 File Offset: 0x000CF826
		public unsafe static int k_ID_MainTex
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RenderChainCommand.NativeFieldInfoPtr_k_ID_MainTex, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderChainCommand.NativeFieldInfoPtr_k_ID_MainTex, (void*)(&value));
			}
		}

		// Token: 0x17000E1F RID: 3615
		// (get) Token: 0x06002CED RID: 11501 RVA: 0x000D1638 File Offset: 0x000CF838
		// (set) Token: 0x06002CEE RID: 11502 RVA: 0x000D1656 File Offset: 0x000CF856
		public unsafe static ProfilerMarker s_ImmediateOverheadMarker
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(RenderChainCommand.NativeFieldInfoPtr_s_ImmediateOverheadMarker, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderChainCommand.NativeFieldInfoPtr_s_ImmediateOverheadMarker, (void*)(&value));
			}
		}

		// Token: 0x06002CEF RID: 11503 RVA: 0x000D1668 File Offset: 0x000CF868
		public static Vector4 RectToClipSpace(Rect rc)
		{
			Matrix4x4 deviceProjectionMatrix = Utility.GetDeviceProjectionMatrix();
			Vector3 vector = deviceProjectionMatrix.MultiplyPoint(new Vector3(rc.xMin, rc.yMin, 0f));
			Vector3 vector2 = deviceProjectionMatrix.MultiplyPoint(new Vector3(rc.xMax, rc.yMax, 0f));
			return new Vector4(Mathf.Min(vector.x, vector2.x), Mathf.Min(vector.y, vector2.y), Mathf.Max(vector.x, vector2.x), Mathf.Max(vector.y, vector2.y));
		}

		// Token: 0x04001F45 RID: 8005
		private static readonly IntPtr NativeFieldInfoPtr_owner;

		// Token: 0x04001F46 RID: 8006
		private static readonly IntPtr NativeFieldInfoPtr_prev;

		// Token: 0x04001F47 RID: 8007
		private static readonly IntPtr NativeFieldInfoPtr_next;

		// Token: 0x04001F48 RID: 8008
		private static readonly IntPtr NativeFieldInfoPtr_closing;

		// Token: 0x04001F49 RID: 8009
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x04001F4A RID: 8010
		private static readonly IntPtr NativeFieldInfoPtr_state;

		// Token: 0x04001F4B RID: 8011
		private static readonly IntPtr NativeFieldInfoPtr_mesh;

		// Token: 0x04001F4C RID: 8012
		private static readonly IntPtr NativeFieldInfoPtr_indexOffset;

		// Token: 0x04001F4D RID: 8013
		private static readonly IntPtr NativeFieldInfoPtr_indexCount;

		// Token: 0x04001F4E RID: 8014
		private static readonly IntPtr NativeFieldInfoPtr_callback;

		// Token: 0x04001F4F RID: 8015
		private static readonly IntPtr NativeFieldInfoPtr_k_ID_MainTex;

		// Token: 0x04001F50 RID: 8016
		private static readonly IntPtr NativeFieldInfoPtr_s_ImmediateOverheadMarker;

		// Token: 0x04001F51 RID: 8017
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Internal_Void_0;

		// Token: 0x04001F52 RID: 8018
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteNonDrawMesh_Internal_Void_DrawParams_Single_byref_Exception_0;

		// Token: 0x04001F53 RID: 8019
		private static readonly IntPtr NativeMethodInfoPtr_Blit_Private_Void_Texture_RenderTexture_Single_0;

		// Token: 0x04001F54 RID: 8020
		private static readonly IntPtr NativeMethodInfoPtr_CombineScissorRects_Private_Static_Rect_Rect_Rect_0;

		// Token: 0x04001F55 RID: 8021
		private static readonly IntPtr NativeMethodInfoPtr_RectPointsToPixelsAndFlipYAxis_Private_Static_RectInt_Rect_Single_0;

		// Token: 0x04001F56 RID: 8022
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
