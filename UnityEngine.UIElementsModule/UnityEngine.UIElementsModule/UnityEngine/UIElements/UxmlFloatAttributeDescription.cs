using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020002D0 RID: 720
	public class UxmlFloatAttributeDescription : TypedUxmlAttributeDescription<float>
	{
		// Token: 0x06002643 RID: 9795 RVA: 0x000B49F8 File Offset: 0x000B2BF8
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 663198, RefRangeEnd = 663216, XrefRangeStart = 663188, XrefRangeEnd = 663198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UxmlFloatAttributeDescription()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UxmlFloatAttributeDescription>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlFloatAttributeDescription.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002644 RID: 9796 RVA: 0x000B4A44 File Offset: 0x000B2C44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 663216, XrefRangeEnd = 663235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override float GetValueFromBag(IUxmlAttributes bag, CreationContext cc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bag);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cc));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UxmlFloatAttributeDescription.NativeMethodInfoPtr_GetValueFromBag_Public_Virtual_Single_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002645 RID: 9797 RVA: 0x000B4AD4 File Offset: 0x000B2CD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 663235, XrefRangeEnd = 663240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ConvertValueToFloat(string v, float defaultValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(v);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlFloatAttributeDescription.NativeMethodInfoPtr_ConvertValueToFloat_Private_Static_Single_String_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002646 RID: 9798 RVA: 0x000B4B40 File Offset: 0x000B2D40
		// Note: this type is marked as 'beforefieldinit'.
		static UxmlFloatAttributeDescription()
		{
			Il2CppClassPointerStore<UxmlFloatAttributeDescription>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "UxmlFloatAttributeDescription");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UxmlFloatAttributeDescription>.NativeClassPtr);
			UxmlFloatAttributeDescription.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlFloatAttributeDescription>.NativeClassPtr, 100667783);
			UxmlFloatAttributeDescription.NativeMethodInfoPtr_GetValueFromBag_Public_Virtual_Single_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlFloatAttributeDescription>.NativeClassPtr, 100667784);
			UxmlFloatAttributeDescription.NativeMethodInfoPtr_ConvertValueToFloat_Private_Static_Single_String_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlFloatAttributeDescription>.NativeClassPtr, 100667785);
		}

		// Token: 0x06002647 RID: 9799 RVA: 0x000B4BAC File Offset: 0x000B2DAC
		public UxmlFloatAttributeDescription(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BE1 RID: 3041
		// (get) Token: 0x06002648 RID: 9800 RVA: 0x00003789 File Offset: 0x00001989
		public override string defaultValueAsString
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x06002649 RID: 9801 RVA: 0x00003789 File Offset: 0x00001989
		public bool TryGetValueFromBag(IUxmlAttributes bag, CreationContext cc, ref float value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04001AD7 RID: 6871
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001AD8 RID: 6872
		private static readonly IntPtr NativeMethodInfoPtr_GetValueFromBag_Public_Virtual_Single_IUxmlAttributes_CreationContext_0;

		// Token: 0x04001AD9 RID: 6873
		private static readonly IntPtr NativeMethodInfoPtr_ConvertValueToFloat_Private_Static_Single_String_Single_0;

		// Token: 0x020002D1 RID: 721
		[ObfuscatedName("UnityEngine.UIElements.UxmlFloatAttributeDescription/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu3StSiSiUnique : Object
		{
			// Token: 0x0600264A RID: 9802 RVA: 0x000B4BB8 File Offset: 0x000B2DB8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu3StSiSiUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UxmlFloatAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StSiSiUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlFloatAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StSiSiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600264B RID: 9803 RVA: 0x000B4C04 File Offset: 0x000B2E04
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 663183, XrefRangeEnd = 663188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _GetValueFromBag_b__3_0(string s, float f)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref f;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlFloatAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StSiSiUnique.NativeMethodInfoPtr__GetValueFromBag_b__3_0_Internal_Single_String_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600264C RID: 9804 RVA: 0x000B4C80 File Offset: 0x000B2E80
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu3StSiSiUnique()
			{
				Il2CppClassPointerStore<UxmlFloatAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StSiSiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UxmlFloatAttributeDescription>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UxmlFloatAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StSiSiUnique>.NativeClassPtr);
				UxmlFloatAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StSiSiUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlFloatAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StSiSiUnique>.NativeClassPtr, "<>9");
				UxmlFloatAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StSiSiUnique.NativeFieldInfoPtr___9__3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlFloatAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StSiSiUnique>.NativeClassPtr, "<>9__3_0");
				UxmlFloatAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StSiSiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlFloatAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StSiSiUnique>.NativeClassPtr, 100667787);
				UxmlFloatAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StSiSiUnique.NativeMethodInfoPtr__GetValueFromBag_b__3_0_Internal_Single_String_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlFloatAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StSiSiUnique>.NativeClassPtr, 100667788);
			}

			// Token: 0x0600264D RID: 9805 RVA: 0x000022B4 File Offset: 0x000004B4
			public ObjectCompilerGeneratedNPrivateSealedObFu3StSiSiUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000BE2 RID: 3042
			// (get) Token: 0x0600264E RID: 9806 RVA: 0x000B4CFC File Offset: 0x000B2EFC
			// (set) Token: 0x0600264F RID: 9807 RVA: 0x000B4D27 File Offset: 0x000B2F27
			public unsafe static UxmlFloatAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StSiSiUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UxmlFloatAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StSiSiUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlFloatAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StSiSiUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UxmlFloatAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StSiSiUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000BE3 RID: 3043
			// (get) Token: 0x06002650 RID: 9808 RVA: 0x000B4D3C File Offset: 0x000B2F3C
			// (set) Token: 0x06002651 RID: 9809 RVA: 0x000B4D67 File Offset: 0x000B2F67
			public unsafe static Func<string, float, float> __9__3_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UxmlFloatAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StSiSiUnique.NativeFieldInfoPtr___9__3_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UxmlFloatAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StSiSiUnique.NativeFieldInfoPtr___9__3_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001ADA RID: 6874
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04001ADB RID: 6875
			private static readonly IntPtr NativeFieldInfoPtr___9__3_0;

			// Token: 0x04001ADC RID: 6876
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001ADD RID: 6877
			private static readonly IntPtr NativeMethodInfoPtr__GetValueFromBag_b__3_0_Internal_Single_String_Single_0;
		}

		// Token: 0x020002D2 RID: 722
		[Serializable]
		public sealed class <>c
		{
		}
	}
}
