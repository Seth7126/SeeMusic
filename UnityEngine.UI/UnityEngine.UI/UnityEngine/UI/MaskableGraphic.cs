using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine.Events;

namespace UnityEngine.UI
{
	// Token: 0x02000056 RID: 86
	public class MaskableGraphic : Graphic
	{
		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060005F1 RID: 1521 RVA: 0x0001F208 File Offset: 0x0001D408
		// (set) Token: 0x060005F2 RID: 1522 RVA: 0x0001F260 File Offset: 0x0001D460
		public unsafe MaskableGraphic.CullStateChangedEvent onCullStateChanged
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaskableGraphic.NativeMethodInfoPtr_get_onCullStateChanged_Public_get_CullStateChangedEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MaskableGraphic.CullStateChangedEvent>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaskableGraphic.NativeMethodInfoPtr_set_onCullStateChanged_Public_set_Void_CullStateChangedEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060005F3 RID: 1523 RVA: 0x0001F2BC File Offset: 0x0001D4BC
		// (set) Token: 0x060005F4 RID: 1524 RVA: 0x0001F30C File Offset: 0x0001D50C
		public unsafe bool maskable
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaskableGraphic.NativeMethodInfoPtr_get_maskable_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaskableGraphic.NativeMethodInfoPtr_set_maskable_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060005F5 RID: 1525 RVA: 0x0001F360 File Offset: 0x0001D560
		// (set) Token: 0x060005F6 RID: 1526 RVA: 0x0001F3B0 File Offset: 0x0001D5B0
		public unsafe bool isMaskingGraphic
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaskableGraphic.NativeMethodInfoPtr_get_isMaskingGraphic_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaskableGraphic.NativeMethodInfoPtr_set_isMaskingGraphic_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x0001F404 File Offset: 0x0001D604
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 998830, XrefRangeEnd = 998841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Material GetModifiedMaterial(Material baseMaterial)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseMaterial);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MaskableGraphic.NativeMethodInfoPtr_GetModifiedMaterial_Public_Virtual_New_Material_Material_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x0001F47C File Offset: 0x0001D67C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 998845, RefRangeEnd = 998846, XrefRangeStart = 998841, XrefRangeEnd = 998845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Cull(Rect clipRect, bool validRect)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref clipRect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref validRect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MaskableGraphic.NativeMethodInfoPtr_Cull_Public_Virtual_New_Void_Rect_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x0001F4F0 File Offset: 0x0001D6F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 998856, RefRangeEnd = 998858, XrefRangeStart = 998846, XrefRangeEnd = 998856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateCull(bool cull)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cull;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaskableGraphic.NativeMethodInfoPtr_UpdateCull_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x0001F544 File Offset: 0x0001D744
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 998858, XrefRangeEnd = 998862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetClipRect(Rect clipRect, bool validRect)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref clipRect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref validRect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MaskableGraphic.NativeMethodInfoPtr_SetClipRect_Public_Virtual_New_Void_Rect_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x0001F5B8 File Offset: 0x0001D7B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 998862, XrefRangeEnd = 998865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetClipSoftness(Vector2 clipSoftness)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref clipSoftness;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MaskableGraphic.NativeMethodInfoPtr_SetClipSoftness_Public_Virtual_New_Void_Vector2_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x0001F618 File Offset: 0x0001D818
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 998868, RefRangeEnd = 998872, XrefRangeStart = 998865, XrefRangeEnd = 998868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MaskableGraphic.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x0001F668 File Offset: 0x0001D868
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 998880, RefRangeEnd = 998885, XrefRangeStart = 998872, XrefRangeEnd = 998880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MaskableGraphic.NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x0001F6B8 File Offset: 0x0001D8B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 998888, RefRangeEnd = 998889, XrefRangeStart = 998885, XrefRangeEnd = 998888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnTransformParentChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MaskableGraphic.NativeMethodInfoPtr_OnTransformParentChanged_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x0001F708 File Offset: 0x0001D908
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ParentMaskStateChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MaskableGraphic.NativeMethodInfoPtr_ParentMaskStateChanged_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0001F758 File Offset: 0x0001D958
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 998892, RefRangeEnd = 998894, XrefRangeStart = 998889, XrefRangeEnd = 998892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnCanvasHierarchyChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MaskableGraphic.NativeMethodInfoPtr_OnCanvasHierarchyChanged_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x0001F7A8 File Offset: 0x0001D9A8
		public unsafe Rect rootCanvasRect
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 998910, RefRangeEnd = 998911, XrefRangeStart = 998894, XrefRangeEnd = 998910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaskableGraphic.NativeMethodInfoPtr_get_rootCanvasRect_Private_get_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x0001F7F8 File Offset: 0x0001D9F8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 998928, RefRangeEnd = 998933, XrefRangeStart = 998911, XrefRangeEnd = 998928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateClipParent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaskableGraphic.NativeMethodInfoPtr_UpdateClipParent_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x0001F83C File Offset: 0x0001DA3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 998934, RefRangeEnd = 998936, XrefRangeStart = 998933, XrefRangeEnd = 998934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RecalculateClipping()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MaskableGraphic.NativeMethodInfoPtr_RecalculateClipping_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x0001F88C File Offset: 0x0001DA8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 998936, XrefRangeEnd = 998941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RecalculateMasking()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MaskableGraphic.NativeMethodInfoPtr_RecalculateMasking_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x0001F8DC File Offset: 0x0001DADC
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 998957, RefRangeEnd = 998967, XrefRangeStart = 998941, XrefRangeEnd = 998957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MaskableGraphic()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaskableGraphic.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x0001F928 File Offset: 0x0001DB28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 998967, XrefRangeEnd = 998968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual GameObject UnityEngine_UI_IClippable_get_gameObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaskableGraphic.NativeMethodInfoPtr_UnityEngine_UI_IClippable_get_gameObject_Private_Virtual_Final_New_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x0001F980 File Offset: 0x0001DB80
		// Note: this type is marked as 'beforefieldinit'.
		static MaskableGraphic()
		{
			Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UI", "MaskableGraphic");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr);
			MaskableGraphic.NativeFieldInfoPtr_m_ShouldRecalculateStencil = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, "m_ShouldRecalculateStencil");
			MaskableGraphic.NativeFieldInfoPtr_m_MaskMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, "m_MaskMaterial");
			MaskableGraphic.NativeFieldInfoPtr_m_ParentMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, "m_ParentMask");
			MaskableGraphic.NativeFieldInfoPtr_m_Maskable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, "m_Maskable");
			MaskableGraphic.NativeFieldInfoPtr_m_IsMaskingGraphic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, "m_IsMaskingGraphic");
			MaskableGraphic.NativeFieldInfoPtr_m_IncludeForMasking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, "m_IncludeForMasking");
			MaskableGraphic.NativeFieldInfoPtr_m_OnCullStateChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, "m_OnCullStateChanged");
			MaskableGraphic.NativeFieldInfoPtr_m_ShouldRecalculate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, "m_ShouldRecalculate");
			MaskableGraphic.NativeFieldInfoPtr_m_StencilValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, "m_StencilValue");
			MaskableGraphic.NativeFieldInfoPtr_m_Corners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, "m_Corners");
			MaskableGraphic.NativeMethodInfoPtr_get_onCullStateChanged_Public_get_CullStateChangedEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, 100664123);
			MaskableGraphic.NativeMethodInfoPtr_set_onCullStateChanged_Public_set_Void_CullStateChangedEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, 100664124);
			MaskableGraphic.NativeMethodInfoPtr_get_maskable_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, 100664125);
			MaskableGraphic.NativeMethodInfoPtr_set_maskable_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, 100664126);
			MaskableGraphic.NativeMethodInfoPtr_get_isMaskingGraphic_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, 100664127);
			MaskableGraphic.NativeMethodInfoPtr_set_isMaskingGraphic_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, 100664128);
			MaskableGraphic.NativeMethodInfoPtr_GetModifiedMaterial_Public_Virtual_New_Material_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, 100664129);
			MaskableGraphic.NativeMethodInfoPtr_Cull_Public_Virtual_New_Void_Rect_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, 100664130);
			MaskableGraphic.NativeMethodInfoPtr_UpdateCull_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, 100664131);
			MaskableGraphic.NativeMethodInfoPtr_SetClipRect_Public_Virtual_New_Void_Rect_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, 100664132);
			MaskableGraphic.NativeMethodInfoPtr_SetClipSoftness_Public_Virtual_New_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, 100664133);
			MaskableGraphic.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, 100664134);
			MaskableGraphic.NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, 100664135);
			MaskableGraphic.NativeMethodInfoPtr_OnTransformParentChanged_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, 100664136);
			MaskableGraphic.NativeMethodInfoPtr_ParentMaskStateChanged_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, 100664137);
			MaskableGraphic.NativeMethodInfoPtr_OnCanvasHierarchyChanged_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, 100664138);
			MaskableGraphic.NativeMethodInfoPtr_get_rootCanvasRect_Private_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, 100664139);
			MaskableGraphic.NativeMethodInfoPtr_UpdateClipParent_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, 100664140);
			MaskableGraphic.NativeMethodInfoPtr_RecalculateClipping_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, 100664141);
			MaskableGraphic.NativeMethodInfoPtr_RecalculateMasking_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, 100664142);
			MaskableGraphic.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, 100664143);
			MaskableGraphic.NativeMethodInfoPtr_UnityEngine_UI_IClippable_get_gameObject_Private_Virtual_Final_New_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, 100664144);
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x0001FC30 File Offset: 0x0001DE30
		public MaskableGraphic(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000609 RID: 1545 RVA: 0x0001FC3C File Offset: 0x0001DE3C
		// (set) Token: 0x0600060A RID: 1546 RVA: 0x0001FC64 File Offset: 0x0001DE64
		public unsafe bool m_ShouldRecalculateStencil
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskableGraphic.NativeFieldInfoPtr_m_ShouldRecalculateStencil);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskableGraphic.NativeFieldInfoPtr_m_ShouldRecalculateStencil)) = value;
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x0001FC88 File Offset: 0x0001DE88
		// (set) Token: 0x0600060C RID: 1548 RVA: 0x0001FCBC File Offset: 0x0001DEBC
		public unsafe Material m_MaskMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskableGraphic.NativeFieldInfoPtr_m_MaskMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskableGraphic.NativeFieldInfoPtr_m_MaskMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x0001FCE4 File Offset: 0x0001DEE4
		// (set) Token: 0x0600060E RID: 1550 RVA: 0x0001FD18 File Offset: 0x0001DF18
		public unsafe RectMask2D m_ParentMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskableGraphic.NativeFieldInfoPtr_m_ParentMask);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectMask2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskableGraphic.NativeFieldInfoPtr_m_ParentMask), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x0001FD40 File Offset: 0x0001DF40
		// (set) Token: 0x06000610 RID: 1552 RVA: 0x0001FD68 File Offset: 0x0001DF68
		public unsafe bool m_Maskable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskableGraphic.NativeFieldInfoPtr_m_Maskable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskableGraphic.NativeFieldInfoPtr_m_Maskable)) = value;
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x0001FD8C File Offset: 0x0001DF8C
		// (set) Token: 0x06000612 RID: 1554 RVA: 0x0001FDB4 File Offset: 0x0001DFB4
		public unsafe bool m_IsMaskingGraphic
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskableGraphic.NativeFieldInfoPtr_m_IsMaskingGraphic);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskableGraphic.NativeFieldInfoPtr_m_IsMaskingGraphic)) = value;
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x0001FDD8 File Offset: 0x0001DFD8
		// (set) Token: 0x06000614 RID: 1556 RVA: 0x0001FE00 File Offset: 0x0001E000
		public unsafe bool m_IncludeForMasking
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskableGraphic.NativeFieldInfoPtr_m_IncludeForMasking);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskableGraphic.NativeFieldInfoPtr_m_IncludeForMasking)) = value;
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x0001FE24 File Offset: 0x0001E024
		// (set) Token: 0x06000616 RID: 1558 RVA: 0x0001FE58 File Offset: 0x0001E058
		public unsafe MaskableGraphic.CullStateChangedEvent m_OnCullStateChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskableGraphic.NativeFieldInfoPtr_m_OnCullStateChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MaskableGraphic.CullStateChangedEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskableGraphic.NativeFieldInfoPtr_m_OnCullStateChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x0001FE80 File Offset: 0x0001E080
		// (set) Token: 0x06000618 RID: 1560 RVA: 0x0001FEA8 File Offset: 0x0001E0A8
		public unsafe bool m_ShouldRecalculate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskableGraphic.NativeFieldInfoPtr_m_ShouldRecalculate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskableGraphic.NativeFieldInfoPtr_m_ShouldRecalculate)) = value;
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x0001FECC File Offset: 0x0001E0CC
		// (set) Token: 0x0600061A RID: 1562 RVA: 0x0001FEF4 File Offset: 0x0001E0F4
		public unsafe int m_StencilValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskableGraphic.NativeFieldInfoPtr_m_StencilValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskableGraphic.NativeFieldInfoPtr_m_StencilValue)) = value;
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x0001FF18 File Offset: 0x0001E118
		// (set) Token: 0x0600061C RID: 1564 RVA: 0x0001FF4C File Offset: 0x0001E14C
		public unsafe Il2CppStructArray<Vector3> m_Corners
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskableGraphic.NativeFieldInfoPtr_m_Corners);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaskableGraphic.NativeFieldInfoPtr_m_Corners), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004CA RID: 1226
		private static readonly IntPtr NativeFieldInfoPtr_m_ShouldRecalculateStencil;

		// Token: 0x040004CB RID: 1227
		private static readonly IntPtr NativeFieldInfoPtr_m_MaskMaterial;

		// Token: 0x040004CC RID: 1228
		private static readonly IntPtr NativeFieldInfoPtr_m_ParentMask;

		// Token: 0x040004CD RID: 1229
		private static readonly IntPtr NativeFieldInfoPtr_m_Maskable;

		// Token: 0x040004CE RID: 1230
		private static readonly IntPtr NativeFieldInfoPtr_m_IsMaskingGraphic;

		// Token: 0x040004CF RID: 1231
		private static readonly IntPtr NativeFieldInfoPtr_m_IncludeForMasking;

		// Token: 0x040004D0 RID: 1232
		private static readonly IntPtr NativeFieldInfoPtr_m_OnCullStateChanged;

		// Token: 0x040004D1 RID: 1233
		private static readonly IntPtr NativeFieldInfoPtr_m_ShouldRecalculate;

		// Token: 0x040004D2 RID: 1234
		private static readonly IntPtr NativeFieldInfoPtr_m_StencilValue;

		// Token: 0x040004D3 RID: 1235
		private static readonly IntPtr NativeFieldInfoPtr_m_Corners;

		// Token: 0x040004D4 RID: 1236
		private static readonly IntPtr NativeMethodInfoPtr_get_onCullStateChanged_Public_get_CullStateChangedEvent_0;

		// Token: 0x040004D5 RID: 1237
		private static readonly IntPtr NativeMethodInfoPtr_set_onCullStateChanged_Public_set_Void_CullStateChangedEvent_0;

		// Token: 0x040004D6 RID: 1238
		private static readonly IntPtr NativeMethodInfoPtr_get_maskable_Public_get_Boolean_0;

		// Token: 0x040004D7 RID: 1239
		private static readonly IntPtr NativeMethodInfoPtr_set_maskable_Public_set_Void_Boolean_0;

		// Token: 0x040004D8 RID: 1240
		private static readonly IntPtr NativeMethodInfoPtr_get_isMaskingGraphic_Public_get_Boolean_0;

		// Token: 0x040004D9 RID: 1241
		private static readonly IntPtr NativeMethodInfoPtr_set_isMaskingGraphic_Public_set_Void_Boolean_0;

		// Token: 0x040004DA RID: 1242
		private static readonly IntPtr NativeMethodInfoPtr_GetModifiedMaterial_Public_Virtual_New_Material_Material_0;

		// Token: 0x040004DB RID: 1243
		private static readonly IntPtr NativeMethodInfoPtr_Cull_Public_Virtual_New_Void_Rect_Boolean_0;

		// Token: 0x040004DC RID: 1244
		private static readonly IntPtr NativeMethodInfoPtr_UpdateCull_Private_Void_Boolean_0;

		// Token: 0x040004DD RID: 1245
		private static readonly IntPtr NativeMethodInfoPtr_SetClipRect_Public_Virtual_New_Void_Rect_Boolean_0;

		// Token: 0x040004DE RID: 1246
		private static readonly IntPtr NativeMethodInfoPtr_SetClipSoftness_Public_Virtual_New_Void_Vector2_0;

		// Token: 0x040004DF RID: 1247
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0;

		// Token: 0x040004E0 RID: 1248
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_0;

		// Token: 0x040004E1 RID: 1249
		private static readonly IntPtr NativeMethodInfoPtr_OnTransformParentChanged_Protected_Virtual_Void_0;

		// Token: 0x040004E2 RID: 1250
		private static readonly IntPtr NativeMethodInfoPtr_ParentMaskStateChanged_Public_Virtual_New_Void_0;

		// Token: 0x040004E3 RID: 1251
		private static readonly IntPtr NativeMethodInfoPtr_OnCanvasHierarchyChanged_Protected_Virtual_Void_0;

		// Token: 0x040004E4 RID: 1252
		private static readonly IntPtr NativeMethodInfoPtr_get_rootCanvasRect_Private_get_Rect_0;

		// Token: 0x040004E5 RID: 1253
		private static readonly IntPtr NativeMethodInfoPtr_UpdateClipParent_Private_Void_0;

		// Token: 0x040004E6 RID: 1254
		private static readonly IntPtr NativeMethodInfoPtr_RecalculateClipping_Public_Virtual_New_Void_0;

		// Token: 0x040004E7 RID: 1255
		private static readonly IntPtr NativeMethodInfoPtr_RecalculateMasking_Public_Virtual_New_Void_0;

		// Token: 0x040004E8 RID: 1256
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x040004E9 RID: 1257
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UI_IClippable_get_gameObject_Private_Virtual_Final_New_GameObject_0;

		// Token: 0x02000057 RID: 87
		[Serializable]
		public class CullStateChangedEvent : UnityEvent<bool>
		{
			// Token: 0x0600061D RID: 1565 RVA: 0x0001FF74 File Offset: 0x0001E174
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 998827, XrefRangeEnd = 998830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CullStateChangedEvent()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MaskableGraphic.CullStateChangedEvent>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaskableGraphic.CullStateChangedEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600061E RID: 1566 RVA: 0x0001FFBF File Offset: 0x0001E1BF
			// Note: this type is marked as 'beforefieldinit'.
			static CullStateChangedEvent()
			{
				Il2CppClassPointerStore<MaskableGraphic.CullStateChangedEvent>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MaskableGraphic>.NativeClassPtr, "CullStateChangedEvent");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MaskableGraphic.CullStateChangedEvent>.NativeClassPtr);
				MaskableGraphic.CullStateChangedEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskableGraphic.CullStateChangedEvent>.NativeClassPtr, 100664145);
			}

			// Token: 0x0600061F RID: 1567 RVA: 0x0001FFF3 File Offset: 0x0001E1F3
			public CullStateChangedEvent(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040004EA RID: 1258
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
