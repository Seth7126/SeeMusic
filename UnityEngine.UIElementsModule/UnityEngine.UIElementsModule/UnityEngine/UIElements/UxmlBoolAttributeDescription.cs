using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020002D9 RID: 729
	public class UxmlBoolAttributeDescription : TypedUxmlAttributeDescription<bool>
	{
		// Token: 0x06002673 RID: 9843 RVA: 0x000B5614 File Offset: 0x000B3814
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 663355, RefRangeEnd = 663377, XrefRangeStart = 663345, XrefRangeEnd = 663355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UxmlBoolAttributeDescription()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UxmlBoolAttributeDescription>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlBoolAttributeDescription.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002674 RID: 9844 RVA: 0x000B5660 File Offset: 0x000B3860
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 663377, XrefRangeEnd = 663396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool GetValueFromBag(IUxmlAttributes bag, CreationContext cc)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UxmlBoolAttributeDescription.NativeMethodInfoPtr_GetValueFromBag_Public_Virtual_Boolean_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002675 RID: 9845 RVA: 0x000B56F0 File Offset: 0x000B38F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 663415, RefRangeEnd = 663416, XrefRangeStart = 663396, XrefRangeEnd = 663415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetValueFromBag(IUxmlAttributes bag, CreationContext cc, ref bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bag);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cc));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlBoolAttributeDescription.NativeMethodInfoPtr_TryGetValueFromBag_Public_Boolean_IUxmlAttributes_CreationContext_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002676 RID: 9846 RVA: 0x000B5788 File Offset: 0x000B3988
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 663416, XrefRangeEnd = 663420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ConvertValueToBool(string v, bool defaultValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(v);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlBoolAttributeDescription.NativeMethodInfoPtr_ConvertValueToBool_Private_Static_Boolean_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002677 RID: 9847 RVA: 0x000B57F4 File Offset: 0x000B39F4
		// Note: this type is marked as 'beforefieldinit'.
		static UxmlBoolAttributeDescription()
		{
			Il2CppClassPointerStore<UxmlBoolAttributeDescription>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "UxmlBoolAttributeDescription");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UxmlBoolAttributeDescription>.NativeClassPtr);
			UxmlBoolAttributeDescription.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlBoolAttributeDescription>.NativeClassPtr, 100667803);
			UxmlBoolAttributeDescription.NativeMethodInfoPtr_GetValueFromBag_Public_Virtual_Boolean_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlBoolAttributeDescription>.NativeClassPtr, 100667804);
			UxmlBoolAttributeDescription.NativeMethodInfoPtr_TryGetValueFromBag_Public_Boolean_IUxmlAttributes_CreationContext_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlBoolAttributeDescription>.NativeClassPtr, 100667805);
			UxmlBoolAttributeDescription.NativeMethodInfoPtr_ConvertValueToBool_Private_Static_Boolean_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlBoolAttributeDescription>.NativeClassPtr, 100667806);
		}

		// Token: 0x06002678 RID: 9848 RVA: 0x000B5874 File Offset: 0x000B3A74
		public UxmlBoolAttributeDescription(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BEB RID: 3051
		// (get) Token: 0x06002679 RID: 9849 RVA: 0x00003789 File Offset: 0x00001989
		public override string defaultValueAsString
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x04001AEF RID: 6895
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001AF0 RID: 6896
		private static readonly IntPtr NativeMethodInfoPtr_GetValueFromBag_Public_Virtual_Boolean_IUxmlAttributes_CreationContext_0;

		// Token: 0x04001AF1 RID: 6897
		private static readonly IntPtr NativeMethodInfoPtr_TryGetValueFromBag_Public_Boolean_IUxmlAttributes_CreationContext_byref_Boolean_0;

		// Token: 0x04001AF2 RID: 6898
		private static readonly IntPtr NativeMethodInfoPtr_ConvertValueToBool_Private_Static_Boolean_String_Boolean_0;

		// Token: 0x020002DA RID: 730
		[ObfuscatedName("UnityEngine.UIElements.UxmlBoolAttributeDescription/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique : Object
		{
			// Token: 0x0600267A RID: 9850 RVA: 0x000B5880 File Offset: 0x000B3A80
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UxmlBoolAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlBoolAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600267B RID: 9851 RVA: 0x000B58CC File Offset: 0x000B3ACC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 663341, XrefRangeEnd = 663345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetValueFromBag_b__3_0(string s, bool b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlBoolAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique.NativeMethodInfoPtr__GetValueFromBag_b__3_0_Internal_Boolean_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600267C RID: 9852 RVA: 0x000B5948 File Offset: 0x000B3B48
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _TryGetValueFromBag_b__4_0(string s, bool b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlBoolAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique.NativeMethodInfoPtr__TryGetValueFromBag_b__4_0_Internal_Boolean_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600267D RID: 9853 RVA: 0x000B59C4 File Offset: 0x000B3BC4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique()
			{
				Il2CppClassPointerStore<UxmlBoolAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UxmlBoolAttributeDescription>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UxmlBoolAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique>.NativeClassPtr);
				UxmlBoolAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlBoolAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique>.NativeClassPtr, "<>9");
				UxmlBoolAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique.NativeFieldInfoPtr___9__3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlBoolAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique>.NativeClassPtr, "<>9__3_0");
				UxmlBoolAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique.NativeFieldInfoPtr___9__4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlBoolAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique>.NativeClassPtr, "<>9__4_0");
				UxmlBoolAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlBoolAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique>.NativeClassPtr, 100667808);
				UxmlBoolAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique.NativeMethodInfoPtr__GetValueFromBag_b__3_0_Internal_Boolean_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlBoolAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique>.NativeClassPtr, 100667809);
				UxmlBoolAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique.NativeMethodInfoPtr__TryGetValueFromBag_b__4_0_Internal_Boolean_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlBoolAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique>.NativeClassPtr, 100667810);
			}

			// Token: 0x0600267E RID: 9854 RVA: 0x000022B4 File Offset: 0x000004B4
			public ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000BEC RID: 3052
			// (get) Token: 0x0600267F RID: 9855 RVA: 0x000B5A68 File Offset: 0x000B3C68
			// (set) Token: 0x06002680 RID: 9856 RVA: 0x000B5A93 File Offset: 0x000B3C93
			public unsafe static UxmlBoolAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UxmlBoolAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlBoolAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UxmlBoolAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000BED RID: 3053
			// (get) Token: 0x06002681 RID: 9857 RVA: 0x000B5AA8 File Offset: 0x000B3CA8
			// (set) Token: 0x06002682 RID: 9858 RVA: 0x000B5AD3 File Offset: 0x000B3CD3
			public unsafe static Func<string, bool, bool> __9__3_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UxmlBoolAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique.NativeFieldInfoPtr___9__3_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, bool, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UxmlBoolAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique.NativeFieldInfoPtr___9__3_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000BEE RID: 3054
			// (get) Token: 0x06002683 RID: 9859 RVA: 0x000B5AE8 File Offset: 0x000B3CE8
			// (set) Token: 0x06002684 RID: 9860 RVA: 0x000B5B13 File Offset: 0x000B3D13
			public unsafe static Func<string, bool, bool> __9__4_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UxmlBoolAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique.NativeFieldInfoPtr___9__4_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, bool, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UxmlBoolAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StBoBoFu3StBoUnique.NativeFieldInfoPtr___9__4_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001AF3 RID: 6899
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04001AF4 RID: 6900
			private static readonly IntPtr NativeFieldInfoPtr___9__3_0;

			// Token: 0x04001AF5 RID: 6901
			private static readonly IntPtr NativeFieldInfoPtr___9__4_0;

			// Token: 0x04001AF6 RID: 6902
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001AF7 RID: 6903
			private static readonly IntPtr NativeMethodInfoPtr__GetValueFromBag_b__3_0_Internal_Boolean_String_Boolean_0;

			// Token: 0x04001AF8 RID: 6904
			private static readonly IntPtr NativeMethodInfoPtr__TryGetValueFromBag_b__4_0_Internal_Boolean_String_Boolean_0;
		}

		// Token: 0x020002DB RID: 731
		[Serializable]
		public sealed class <>c
		{
		}
	}
}
