using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000163 RID: 355
	public class AbstractProgressBar : BindableElement
	{
		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x0600129E RID: 4766 RVA: 0x0005ACBD File Offset: 0x00058EBD
		// (set) Token: 0x06001278 RID: 4728 RVA: 0x0005A354 File Offset: 0x00058554
		public unsafe string title
		{
			get
			{
				return this.m_Title.text;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641967, XrefRangeEnd = 641968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbstractProgressBar.NativeMethodInfoPtr_set_title_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06001279 RID: 4729 RVA: 0x0005A3B0 File Offset: 0x000585B0
		// (set) Token: 0x0600127A RID: 4730 RVA: 0x0005A400 File Offset: 0x00058600
		public unsafe float lowValue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbstractProgressBar.NativeMethodInfoPtr_get_lowValue_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641968, XrefRangeEnd = 641969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbstractProgressBar.NativeMethodInfoPtr_set_lowValue_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x0600127B RID: 4731 RVA: 0x0005A454 File Offset: 0x00058654
		// (set) Token: 0x0600127C RID: 4732 RVA: 0x0005A4A4 File Offset: 0x000586A4
		public unsafe float highValue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbstractProgressBar.NativeMethodInfoPtr_get_highValue_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641969, XrefRangeEnd = 641970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbstractProgressBar.NativeMethodInfoPtr_set_highValue_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600127D RID: 4733 RVA: 0x0005A4F8 File Offset: 0x000586F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 642022, RefRangeEnd = 642023, XrefRangeStart = 641970, XrefRangeEnd = 642022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AbstractProgressBar()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AbstractProgressBar>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbstractProgressBar.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600127E RID: 4734 RVA: 0x0005A544 File Offset: 0x00058744
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642023, XrefRangeEnd = 642024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnGeometryChanged(GeometryChangedEvent e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbstractProgressBar.NativeMethodInfoPtr_OnGeometryChanged_Private_Void_GeometryChangedEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x0600127F RID: 4735 RVA: 0x0005A5A0 File Offset: 0x000587A0
		// (set) Token: 0x06001280 RID: 4736 RVA: 0x0005A5FC File Offset: 0x000587FC
		public unsafe virtual float value
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AbstractProgressBar.NativeMethodInfoPtr_get_value_Public_Virtual_New_get_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642024, XrefRangeEnd = 642031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AbstractProgressBar.NativeMethodInfoPtr_set_value_Public_Virtual_New_set_Void_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001281 RID: 4737 RVA: 0x0005A65C File Offset: 0x0005885C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642031, XrefRangeEnd = 642074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetValueWithoutNotify(float newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newValue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbstractProgressBar.NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_Final_New_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001282 RID: 4738 RVA: 0x0005A6B0 File Offset: 0x000588B0
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 642088, RefRangeEnd = 642095, XrefRangeStart = 642074, XrefRangeEnd = 642088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetProgress(float p)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref p;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbstractProgressBar.NativeMethodInfoPtr_SetProgress_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001283 RID: 4739 RVA: 0x0005A704 File Offset: 0x00058904
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642095, XrefRangeEnd = 642102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float CalculateProgressWidth(float width)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbstractProgressBar.NativeMethodInfoPtr_CalculateProgressWidth_Private_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x0005A768 File Offset: 0x00058968
		// Note: this type is marked as 'beforefieldinit'.
		static AbstractProgressBar()
		{
			Il2CppClassPointerStore<AbstractProgressBar>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "AbstractProgressBar");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AbstractProgressBar>.NativeClassPtr);
			AbstractProgressBar.NativeFieldInfoPtr_ussClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbstractProgressBar>.NativeClassPtr, "ussClassName");
			AbstractProgressBar.NativeFieldInfoPtr_containerUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbstractProgressBar>.NativeClassPtr, "containerUssClassName");
			AbstractProgressBar.NativeFieldInfoPtr_titleUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbstractProgressBar>.NativeClassPtr, "titleUssClassName");
			AbstractProgressBar.NativeFieldInfoPtr_titleContainerUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbstractProgressBar>.NativeClassPtr, "titleContainerUssClassName");
			AbstractProgressBar.NativeFieldInfoPtr_progressUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbstractProgressBar>.NativeClassPtr, "progressUssClassName");
			AbstractProgressBar.NativeFieldInfoPtr_backgroundUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbstractProgressBar>.NativeClassPtr, "backgroundUssClassName");
			AbstractProgressBar.NativeFieldInfoPtr_m_Background = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbstractProgressBar>.NativeClassPtr, "m_Background");
			AbstractProgressBar.NativeFieldInfoPtr_m_Progress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbstractProgressBar>.NativeClassPtr, "m_Progress");
			AbstractProgressBar.NativeFieldInfoPtr_m_Title = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbstractProgressBar>.NativeClassPtr, "m_Title");
			AbstractProgressBar.NativeFieldInfoPtr_m_LowValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbstractProgressBar>.NativeClassPtr, "m_LowValue");
			AbstractProgressBar.NativeFieldInfoPtr_m_HighValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbstractProgressBar>.NativeClassPtr, "m_HighValue");
			AbstractProgressBar.NativeFieldInfoPtr_m_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbstractProgressBar>.NativeClassPtr, "m_Value");
			AbstractProgressBar.NativeMethodInfoPtr_set_title_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbstractProgressBar>.NativeClassPtr, 100665470);
			AbstractProgressBar.NativeMethodInfoPtr_get_lowValue_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbstractProgressBar>.NativeClassPtr, 100665471);
			AbstractProgressBar.NativeMethodInfoPtr_set_lowValue_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbstractProgressBar>.NativeClassPtr, 100665472);
			AbstractProgressBar.NativeMethodInfoPtr_get_highValue_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbstractProgressBar>.NativeClassPtr, 100665473);
			AbstractProgressBar.NativeMethodInfoPtr_set_highValue_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbstractProgressBar>.NativeClassPtr, 100665474);
			AbstractProgressBar.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbstractProgressBar>.NativeClassPtr, 100665475);
			AbstractProgressBar.NativeMethodInfoPtr_OnGeometryChanged_Private_Void_GeometryChangedEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbstractProgressBar>.NativeClassPtr, 100665476);
			AbstractProgressBar.NativeMethodInfoPtr_get_value_Public_Virtual_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbstractProgressBar>.NativeClassPtr, 100665477);
			AbstractProgressBar.NativeMethodInfoPtr_set_value_Public_Virtual_New_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbstractProgressBar>.NativeClassPtr, 100665478);
			AbstractProgressBar.NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_Final_New_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbstractProgressBar>.NativeClassPtr, 100665479);
			AbstractProgressBar.NativeMethodInfoPtr_SetProgress_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbstractProgressBar>.NativeClassPtr, 100665480);
			AbstractProgressBar.NativeMethodInfoPtr_CalculateProgressWidth_Private_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbstractProgressBar>.NativeClassPtr, 100665481);
		}

		// Token: 0x06001285 RID: 4741 RVA: 0x00030CEC File Offset: 0x0002EEEC
		public AbstractProgressBar(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06001286 RID: 4742 RVA: 0x0005A978 File Offset: 0x00058B78
		// (set) Token: 0x06001287 RID: 4743 RVA: 0x0005A998 File Offset: 0x00058B98
		public unsafe static string ussClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AbstractProgressBar.NativeFieldInfoPtr_ussClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AbstractProgressBar.NativeFieldInfoPtr_ussClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06001288 RID: 4744 RVA: 0x0005A9B0 File Offset: 0x00058BB0
		// (set) Token: 0x06001289 RID: 4745 RVA: 0x0005A9D0 File Offset: 0x00058BD0
		public unsafe static string containerUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AbstractProgressBar.NativeFieldInfoPtr_containerUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AbstractProgressBar.NativeFieldInfoPtr_containerUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x0600128A RID: 4746 RVA: 0x0005A9E8 File Offset: 0x00058BE8
		// (set) Token: 0x0600128B RID: 4747 RVA: 0x0005AA08 File Offset: 0x00058C08
		public unsafe static string titleUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AbstractProgressBar.NativeFieldInfoPtr_titleUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AbstractProgressBar.NativeFieldInfoPtr_titleUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x0600128C RID: 4748 RVA: 0x0005AA20 File Offset: 0x00058C20
		// (set) Token: 0x0600128D RID: 4749 RVA: 0x0005AA40 File Offset: 0x00058C40
		public unsafe static string titleContainerUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AbstractProgressBar.NativeFieldInfoPtr_titleContainerUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AbstractProgressBar.NativeFieldInfoPtr_titleContainerUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x0600128E RID: 4750 RVA: 0x0005AA58 File Offset: 0x00058C58
		// (set) Token: 0x0600128F RID: 4751 RVA: 0x0005AA78 File Offset: 0x00058C78
		public unsafe static string progressUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AbstractProgressBar.NativeFieldInfoPtr_progressUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AbstractProgressBar.NativeFieldInfoPtr_progressUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06001290 RID: 4752 RVA: 0x0005AA90 File Offset: 0x00058C90
		// (set) Token: 0x06001291 RID: 4753 RVA: 0x0005AAB0 File Offset: 0x00058CB0
		public unsafe static string backgroundUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AbstractProgressBar.NativeFieldInfoPtr_backgroundUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AbstractProgressBar.NativeFieldInfoPtr_backgroundUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06001292 RID: 4754 RVA: 0x0005AAC8 File Offset: 0x00058CC8
		// (set) Token: 0x06001293 RID: 4755 RVA: 0x0005AAFC File Offset: 0x00058CFC
		public unsafe VisualElement m_Background
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbstractProgressBar.NativeFieldInfoPtr_m_Background);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbstractProgressBar.NativeFieldInfoPtr_m_Background), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06001294 RID: 4756 RVA: 0x0005AB24 File Offset: 0x00058D24
		// (set) Token: 0x06001295 RID: 4757 RVA: 0x0005AB58 File Offset: 0x00058D58
		public unsafe VisualElement m_Progress
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbstractProgressBar.NativeFieldInfoPtr_m_Progress);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbstractProgressBar.NativeFieldInfoPtr_m_Progress), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06001296 RID: 4758 RVA: 0x0005AB80 File Offset: 0x00058D80
		// (set) Token: 0x06001297 RID: 4759 RVA: 0x0005ABB4 File Offset: 0x00058DB4
		public unsafe Label m_Title
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbstractProgressBar.NativeFieldInfoPtr_m_Title);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Label>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbstractProgressBar.NativeFieldInfoPtr_m_Title), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06001298 RID: 4760 RVA: 0x0005ABDC File Offset: 0x00058DDC
		// (set) Token: 0x06001299 RID: 4761 RVA: 0x0005AC04 File Offset: 0x00058E04
		public unsafe float m_LowValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbstractProgressBar.NativeFieldInfoPtr_m_LowValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbstractProgressBar.NativeFieldInfoPtr_m_LowValue)) = value;
			}
		}

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x0600129A RID: 4762 RVA: 0x0005AC28 File Offset: 0x00058E28
		// (set) Token: 0x0600129B RID: 4763 RVA: 0x0005AC50 File Offset: 0x00058E50
		public unsafe float m_HighValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbstractProgressBar.NativeFieldInfoPtr_m_HighValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbstractProgressBar.NativeFieldInfoPtr_m_HighValue)) = value;
			}
		}

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x0600129C RID: 4764 RVA: 0x0005AC74 File Offset: 0x00058E74
		// (set) Token: 0x0600129D RID: 4765 RVA: 0x0005AC9C File Offset: 0x00058E9C
		public unsafe float m_Value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbstractProgressBar.NativeFieldInfoPtr_m_Value);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbstractProgressBar.NativeFieldInfoPtr_m_Value)) = value;
			}
		}

		// Token: 0x04000CFB RID: 3323
		private static readonly IntPtr NativeFieldInfoPtr_ussClassName;

		// Token: 0x04000CFC RID: 3324
		private static readonly IntPtr NativeFieldInfoPtr_containerUssClassName;

		// Token: 0x04000CFD RID: 3325
		private static readonly IntPtr NativeFieldInfoPtr_titleUssClassName;

		// Token: 0x04000CFE RID: 3326
		private static readonly IntPtr NativeFieldInfoPtr_titleContainerUssClassName;

		// Token: 0x04000CFF RID: 3327
		private static readonly IntPtr NativeFieldInfoPtr_progressUssClassName;

		// Token: 0x04000D00 RID: 3328
		private static readonly IntPtr NativeFieldInfoPtr_backgroundUssClassName;

		// Token: 0x04000D01 RID: 3329
		private static readonly IntPtr NativeFieldInfoPtr_m_Background;

		// Token: 0x04000D02 RID: 3330
		private static readonly IntPtr NativeFieldInfoPtr_m_Progress;

		// Token: 0x04000D03 RID: 3331
		private static readonly IntPtr NativeFieldInfoPtr_m_Title;

		// Token: 0x04000D04 RID: 3332
		private static readonly IntPtr NativeFieldInfoPtr_m_LowValue;

		// Token: 0x04000D05 RID: 3333
		private static readonly IntPtr NativeFieldInfoPtr_m_HighValue;

		// Token: 0x04000D06 RID: 3334
		private static readonly IntPtr NativeFieldInfoPtr_m_Value;

		// Token: 0x04000D07 RID: 3335
		private static readonly IntPtr NativeMethodInfoPtr_set_title_Public_set_Void_String_0;

		// Token: 0x04000D08 RID: 3336
		private static readonly IntPtr NativeMethodInfoPtr_get_lowValue_Public_get_Single_0;

		// Token: 0x04000D09 RID: 3337
		private static readonly IntPtr NativeMethodInfoPtr_set_lowValue_Public_set_Void_Single_0;

		// Token: 0x04000D0A RID: 3338
		private static readonly IntPtr NativeMethodInfoPtr_get_highValue_Public_get_Single_0;

		// Token: 0x04000D0B RID: 3339
		private static readonly IntPtr NativeMethodInfoPtr_set_highValue_Public_set_Void_Single_0;

		// Token: 0x04000D0C RID: 3340
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000D0D RID: 3341
		private static readonly IntPtr NativeMethodInfoPtr_OnGeometryChanged_Private_Void_GeometryChangedEvent_0;

		// Token: 0x04000D0E RID: 3342
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_Virtual_New_get_Single_0;

		// Token: 0x04000D0F RID: 3343
		private static readonly IntPtr NativeMethodInfoPtr_set_value_Public_Virtual_New_set_Void_Single_0;

		// Token: 0x04000D10 RID: 3344
		private static readonly IntPtr NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_Final_New_Void_Single_0;

		// Token: 0x04000D11 RID: 3345
		private static readonly IntPtr NativeMethodInfoPtr_SetProgress_Private_Void_Single_0;

		// Token: 0x04000D12 RID: 3346
		private static readonly IntPtr NativeMethodInfoPtr_CalculateProgressWidth_Private_Single_Single_0;

		// Token: 0x02000164 RID: 356
		public new class UxmlTraits : BindableElement.UxmlTraits
		{
			// Token: 0x0600129F RID: 4767 RVA: 0x0005ACCC File Offset: 0x00058ECC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641923, XrefRangeEnd = 641930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bag);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cc));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AbstractProgressBar.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060012A0 RID: 4768 RVA: 0x0005AD68 File Offset: 0x00058F68
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 641930, XrefRangeEnd = 641967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlTraits()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AbstractProgressBar.UxmlTraits>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbstractProgressBar.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060012A1 RID: 4769 RVA: 0x0005ADB4 File Offset: 0x00058FB4
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlTraits()
			{
				Il2CppClassPointerStore<AbstractProgressBar.UxmlTraits>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AbstractProgressBar>.NativeClassPtr, "UxmlTraits");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AbstractProgressBar.UxmlTraits>.NativeClassPtr);
				AbstractProgressBar.UxmlTraits.NativeFieldInfoPtr_m_LowValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbstractProgressBar.UxmlTraits>.NativeClassPtr, "m_LowValue");
				AbstractProgressBar.UxmlTraits.NativeFieldInfoPtr_m_HighValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbstractProgressBar.UxmlTraits>.NativeClassPtr, "m_HighValue");
				AbstractProgressBar.UxmlTraits.NativeFieldInfoPtr_m_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbstractProgressBar.UxmlTraits>.NativeClassPtr, "m_Value");
				AbstractProgressBar.UxmlTraits.NativeFieldInfoPtr_m_Title = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbstractProgressBar.UxmlTraits>.NativeClassPtr, "m_Title");
				AbstractProgressBar.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbstractProgressBar.UxmlTraits>.NativeClassPtr, 100665483);
				AbstractProgressBar.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbstractProgressBar.UxmlTraits>.NativeClassPtr, 100665484);
			}

			// Token: 0x060012A2 RID: 4770 RVA: 0x000310C3 File Offset: 0x0002F2C3
			public UxmlTraits(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000588 RID: 1416
			// (get) Token: 0x060012A3 RID: 4771 RVA: 0x0005AE58 File Offset: 0x00059058
			// (set) Token: 0x060012A4 RID: 4772 RVA: 0x0005AE8C File Offset: 0x0005908C
			public unsafe UxmlFloatAttributeDescription m_LowValue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbstractProgressBar.UxmlTraits.NativeFieldInfoPtr_m_LowValue);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlFloatAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbstractProgressBar.UxmlTraits.NativeFieldInfoPtr_m_LowValue), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000589 RID: 1417
			// (get) Token: 0x060012A5 RID: 4773 RVA: 0x0005AEB4 File Offset: 0x000590B4
			// (set) Token: 0x060012A6 RID: 4774 RVA: 0x0005AEE8 File Offset: 0x000590E8
			public unsafe UxmlFloatAttributeDescription m_HighValue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbstractProgressBar.UxmlTraits.NativeFieldInfoPtr_m_HighValue);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlFloatAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbstractProgressBar.UxmlTraits.NativeFieldInfoPtr_m_HighValue), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700058A RID: 1418
			// (get) Token: 0x060012A7 RID: 4775 RVA: 0x0005AF10 File Offset: 0x00059110
			// (set) Token: 0x060012A8 RID: 4776 RVA: 0x0005AF44 File Offset: 0x00059144
			public unsafe UxmlFloatAttributeDescription m_Value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbstractProgressBar.UxmlTraits.NativeFieldInfoPtr_m_Value);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlFloatAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbstractProgressBar.UxmlTraits.NativeFieldInfoPtr_m_Value), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700058B RID: 1419
			// (get) Token: 0x060012A9 RID: 4777 RVA: 0x0005AF6C File Offset: 0x0005916C
			// (set) Token: 0x060012AA RID: 4778 RVA: 0x0005AFA0 File Offset: 0x000591A0
			public unsafe UxmlStringAttributeDescription m_Title
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbstractProgressBar.UxmlTraits.NativeFieldInfoPtr_m_Title);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlStringAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbstractProgressBar.UxmlTraits.NativeFieldInfoPtr_m_Title), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000D13 RID: 3347
			private static readonly IntPtr NativeFieldInfoPtr_m_LowValue;

			// Token: 0x04000D14 RID: 3348
			private static readonly IntPtr NativeFieldInfoPtr_m_HighValue;

			// Token: 0x04000D15 RID: 3349
			private static readonly IntPtr NativeFieldInfoPtr_m_Value;

			// Token: 0x04000D16 RID: 3350
			private static readonly IntPtr NativeFieldInfoPtr_m_Title;

			// Token: 0x04000D17 RID: 3351
			private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0;

			// Token: 0x04000D18 RID: 3352
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
