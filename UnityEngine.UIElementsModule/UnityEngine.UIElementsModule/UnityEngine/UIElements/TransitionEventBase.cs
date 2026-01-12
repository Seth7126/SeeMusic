using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000230 RID: 560
	public class TransitionEventBase<T> : EventBase<T> where T : TransitionEventBase<T>, new()
	{
		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x06001C6D RID: 7277 RVA: 0x000870D0 File Offset: 0x000852D0
		public unsafe virtual StylePropertyNameCollection stylePropertyNames
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransitionEventBase<T>.NativeMethodInfoPtr_get_stylePropertyNames_Public_Virtual_Final_New_get_StylePropertyNameCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new StylePropertyNameCollection(intPtr);
			}
		}

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x06001C79 RID: 7289 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x06001C6E RID: 7278 RVA: 0x0008711C File Offset: 0x0008531C
		public unsafe double elapsedTime
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransitionEventBase<T>.NativeMethodInfoPtr_set_elapsedTime_Protected_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001C6F RID: 7279 RVA: 0x00087170 File Offset: 0x00085370
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 652227, RefRangeEnd = 652231, XrefRangeStart = 652217, XrefRangeEnd = 652227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TransitionEventBase()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TransitionEventBase<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransitionEventBase<T>.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C70 RID: 7280 RVA: 0x000871BC File Offset: 0x000853BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 651061, RefRangeEnd = 651063, XrefRangeStart = 651061, XrefRangeEnd = 651063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TransitionEventBase<T>.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C71 RID: 7281 RVA: 0x0008720C File Offset: 0x0008540C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652231, XrefRangeEnd = 652235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void LocalInit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransitionEventBase<T>.NativeMethodInfoPtr_LocalInit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C72 RID: 7282 RVA: 0x00087250 File Offset: 0x00085450
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 652248, RefRangeEnd = 652253, XrefRangeStart = 652235, XrefRangeEnd = 652248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetPooled(StylePropertyName stylePropertyName, double elapsedTime)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(stylePropertyName));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elapsedTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransitionEventBase<T>.NativeMethodInfoPtr_GetPooled_Public_Static_T_StylePropertyName_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06001C73 RID: 7283 RVA: 0x000872C0 File Offset: 0x000854C0
		// Note: this type is marked as 'beforefieldinit'.
		static TransitionEventBase()
		{
			Il2CppClassPointerStore<TransitionEventBase<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TransitionEventBase`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TransitionEventBase<T>>.NativeClassPtr);
			TransitionEventBase<T>.NativeFieldInfoPtr_field_Private_StylePropertyNameCollection_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TransitionEventBase<T>>.NativeClassPtr, "<stylePropertyNames>k__BackingField");
			TransitionEventBase<T>.NativeFieldInfoPtr_field_Private_Double_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TransitionEventBase<T>>.NativeClassPtr, "<elapsedTime>k__BackingField");
			TransitionEventBase<T>.NativeMethodInfoPtr_get_stylePropertyNames_Public_Virtual_Final_New_get_StylePropertyNameCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransitionEventBase<T>>.NativeClassPtr, 100666630);
			TransitionEventBase<T>.NativeMethodInfoPtr_set_elapsedTime_Protected_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransitionEventBase<T>>.NativeClassPtr, 100666631);
			TransitionEventBase<T>.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransitionEventBase<T>>.NativeClassPtr, 100666632);
			TransitionEventBase<T>.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransitionEventBase<T>>.NativeClassPtr, 100666633);
			TransitionEventBase<T>.NativeMethodInfoPtr_LocalInit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransitionEventBase<T>>.NativeClassPtr, 100666634);
			TransitionEventBase<T>.NativeMethodInfoPtr_GetPooled_Public_Static_T_StylePropertyName_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransitionEventBase<T>>.NativeClassPtr, 100666635);
		}

		// Token: 0x06001C74 RID: 7284 RVA: 0x00073A6B File Offset: 0x00071C6B
		public TransitionEventBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x06001C75 RID: 7285 RVA: 0x000873CC File Offset: 0x000855CC
		// (set) Token: 0x06001C76 RID: 7286 RVA: 0x000873FE File Offset: 0x000855FE
		public StylePropertyNameCollection field_Private_StylePropertyNameCollection_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TransitionEventBase<T>.NativeFieldInfoPtr_field_Private_StylePropertyNameCollection_0);
				return new StylePropertyNameCollection(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StylePropertyNameCollection>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TransitionEventBase<T>.NativeFieldInfoPtr_field_Private_StylePropertyNameCollection_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<StylePropertyNameCollection>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x06001C77 RID: 7287 RVA: 0x00087434 File Offset: 0x00085634
		// (set) Token: 0x06001C78 RID: 7288 RVA: 0x0008745C File Offset: 0x0008565C
		public unsafe double field_Private_Double_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TransitionEventBase<T>.NativeFieldInfoPtr_field_Private_Double_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TransitionEventBase<T>.NativeFieldInfoPtr_field_Private_Double_0)) = value;
			}
		}

		// Token: 0x06001C7A RID: 7290 RVA: 0x00003789 File Offset: 0x00001989
		public bool AffectsProperty(StylePropertyName stylePropertyName)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04001399 RID: 5017
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_StylePropertyNameCollection_0;

		// Token: 0x0400139A RID: 5018
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_0;

		// Token: 0x0400139B RID: 5019
		private static readonly IntPtr NativeMethodInfoPtr_get_stylePropertyNames_Public_Virtual_Final_New_get_StylePropertyNameCollection_0;

		// Token: 0x0400139C RID: 5020
		private static readonly IntPtr NativeMethodInfoPtr_set_elapsedTime_Protected_set_Void_Double_0;

		// Token: 0x0400139D RID: 5021
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x0400139E RID: 5022
		private static readonly IntPtr NativeMethodInfoPtr_Init_Protected_Virtual_Void_0;

		// Token: 0x0400139F RID: 5023
		private static readonly IntPtr NativeMethodInfoPtr_LocalInit_Private_Void_0;

		// Token: 0x040013A0 RID: 5024
		private static readonly IntPtr NativeMethodInfoPtr_GetPooled_Public_Static_T_StylePropertyName_Double_0;
	}
}
