using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020001C2 RID: 450
	public class PointerCaptureEventBase<T> : EventBase<T> where T : PointerCaptureEventBase<T>, new()
	{
		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x06001874 RID: 6260 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x06001867 RID: 6247 RVA: 0x000736EC File Offset: 0x000718EC
		public unsafe IEventHandler relatedTarget
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerCaptureEventBase<T>.NativeMethodInfoPtr_set_relatedTarget_Private_set_Void_IEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06001868 RID: 6248 RVA: 0x00073748 File Offset: 0x00071948
		// (set) Token: 0x06001869 RID: 6249 RVA: 0x00073798 File Offset: 0x00071998
		public unsafe virtual int pointerId
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerCaptureEventBase<T>.NativeMethodInfoPtr_get_pointerId_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerCaptureEventBase<T>.NativeMethodInfoPtr_set_pointerId_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600186A RID: 6250 RVA: 0x000737EC File Offset: 0x000719EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 648805, RefRangeEnd = 648807, XrefRangeStart = 648802, XrefRangeEnd = 648805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PointerCaptureEventBase<T>.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600186B RID: 6251 RVA: 0x0007383C File Offset: 0x00071A3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 648807, XrefRangeEnd = 648812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void LocalInit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerCaptureEventBase<T>.NativeMethodInfoPtr_LocalInit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600186C RID: 6252 RVA: 0x00073880 File Offset: 0x00071A80
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 648822, RefRangeEnd = 648826, XrefRangeStart = 648812, XrefRangeEnd = 648822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetPooled(IEventHandler target, IEventHandler relatedTarget, int pointerId)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(relatedTarget);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointerId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerCaptureEventBase<T>.NativeMethodInfoPtr_GetPooled_Public_Static_T_IEventHandler_IEventHandler_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x0600186D RID: 6253 RVA: 0x00073900 File Offset: 0x00071B00
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 648828, RefRangeEnd = 648832, XrefRangeStart = 648826, XrefRangeEnd = 648828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PointerCaptureEventBase()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PointerCaptureEventBase<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerCaptureEventBase<T>.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600186E RID: 6254 RVA: 0x0007394C File Offset: 0x00071B4C
		// Note: this type is marked as 'beforefieldinit'.
		static PointerCaptureEventBase()
		{
			Il2CppClassPointerStore<PointerCaptureEventBase<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "PointerCaptureEventBase`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PointerCaptureEventBase<T>>.NativeClassPtr);
			PointerCaptureEventBase<T>.NativeFieldInfoPtr_field_Private_IEventHandler_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerCaptureEventBase<T>>.NativeClassPtr, "<relatedTarget>k__BackingField");
			PointerCaptureEventBase<T>.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerCaptureEventBase<T>>.NativeClassPtr, "<pointerId>k__BackingField");
			PointerCaptureEventBase<T>.NativeMethodInfoPtr_set_relatedTarget_Private_set_Void_IEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerCaptureEventBase<T>>.NativeClassPtr, 100666058);
			PointerCaptureEventBase<T>.NativeMethodInfoPtr_get_pointerId_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerCaptureEventBase<T>>.NativeClassPtr, 100666059);
			PointerCaptureEventBase<T>.NativeMethodInfoPtr_set_pointerId_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerCaptureEventBase<T>>.NativeClassPtr, 100666060);
			PointerCaptureEventBase<T>.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerCaptureEventBase<T>>.NativeClassPtr, 100666061);
			PointerCaptureEventBase<T>.NativeMethodInfoPtr_LocalInit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerCaptureEventBase<T>>.NativeClassPtr, 100666062);
			PointerCaptureEventBase<T>.NativeMethodInfoPtr_GetPooled_Public_Static_T_IEventHandler_IEventHandler_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerCaptureEventBase<T>>.NativeClassPtr, 100666063);
			PointerCaptureEventBase<T>.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerCaptureEventBase<T>>.NativeClassPtr, 100666064);
		}

		// Token: 0x0600186F RID: 6255 RVA: 0x00073A6B File Offset: 0x00071C6B
		public PointerCaptureEventBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06001870 RID: 6256 RVA: 0x00073A74 File Offset: 0x00071C74
		// (set) Token: 0x06001871 RID: 6257 RVA: 0x00073AA8 File Offset: 0x00071CA8
		public new unsafe IEventHandler field_Private_IEventHandler_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerCaptureEventBase<T>.NativeFieldInfoPtr_field_Private_IEventHandler_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerCaptureEventBase<T>.NativeFieldInfoPtr_field_Private_IEventHandler_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x06001872 RID: 6258 RVA: 0x00073AD0 File Offset: 0x00071CD0
		// (set) Token: 0x06001873 RID: 6259 RVA: 0x00073AF8 File Offset: 0x00071CF8
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerCaptureEventBase<T>.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerCaptureEventBase<T>.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x040010A9 RID: 4265
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IEventHandler_0;

		// Token: 0x040010AA RID: 4266
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x040010AB RID: 4267
		private static readonly IntPtr NativeMethodInfoPtr_set_relatedTarget_Private_set_Void_IEventHandler_0;

		// Token: 0x040010AC RID: 4268
		private static readonly IntPtr NativeMethodInfoPtr_get_pointerId_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x040010AD RID: 4269
		private static readonly IntPtr NativeMethodInfoPtr_set_pointerId_Private_set_Void_Int32_0;

		// Token: 0x040010AE RID: 4270
		private static readonly IntPtr NativeMethodInfoPtr_Init_Protected_Virtual_Void_0;

		// Token: 0x040010AF RID: 4271
		private static readonly IntPtr NativeMethodInfoPtr_LocalInit_Private_Void_0;

		// Token: 0x040010B0 RID: 4272
		private static readonly IntPtr NativeMethodInfoPtr_GetPooled_Public_Static_T_IEventHandler_IEventHandler_Int32_0;

		// Token: 0x040010B1 RID: 4273
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
