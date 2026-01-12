using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020002D3 RID: 723
	public class UxmlIntAttributeDescription : TypedUxmlAttributeDescription<int>
	{
		// Token: 0x06002652 RID: 9810 RVA: 0x000B4D7C File Offset: 0x000B2F7C
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 663251, RefRangeEnd = 663263, XrefRangeStart = 663241, XrefRangeEnd = 663251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UxmlIntAttributeDescription()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UxmlIntAttributeDescription>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlIntAttributeDescription.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002653 RID: 9811 RVA: 0x000B4DC8 File Offset: 0x000B2FC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 663263, XrefRangeEnd = 663282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetValueFromBag(IUxmlAttributes bag, CreationContext cc)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UxmlIntAttributeDescription.NativeMethodInfoPtr_GetValueFromBag_Public_Virtual_Int32_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002654 RID: 9812 RVA: 0x000B4E58 File Offset: 0x000B3058
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 663301, RefRangeEnd = 663306, XrefRangeStart = 663282, XrefRangeEnd = 663301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetValueFromBag(IUxmlAttributes bag, CreationContext cc, ref int value)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlIntAttributeDescription.NativeMethodInfoPtr_TryGetValueFromBag_Public_Boolean_IUxmlAttributes_CreationContext_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002655 RID: 9813 RVA: 0x000B4EF0 File Offset: 0x000B30F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 663306, XrefRangeEnd = 663307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ConvertValueToInt(string v, int defaultValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(v);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlIntAttributeDescription.NativeMethodInfoPtr_ConvertValueToInt_Private_Static_Int32_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002656 RID: 9814 RVA: 0x000B4F5C File Offset: 0x000B315C
		// Note: this type is marked as 'beforefieldinit'.
		static UxmlIntAttributeDescription()
		{
			Il2CppClassPointerStore<UxmlIntAttributeDescription>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "UxmlIntAttributeDescription");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UxmlIntAttributeDescription>.NativeClassPtr);
			UxmlIntAttributeDescription.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlIntAttributeDescription>.NativeClassPtr, 100667789);
			UxmlIntAttributeDescription.NativeMethodInfoPtr_GetValueFromBag_Public_Virtual_Int32_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlIntAttributeDescription>.NativeClassPtr, 100667790);
			UxmlIntAttributeDescription.NativeMethodInfoPtr_TryGetValueFromBag_Public_Boolean_IUxmlAttributes_CreationContext_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlIntAttributeDescription>.NativeClassPtr, 100667791);
			UxmlIntAttributeDescription.NativeMethodInfoPtr_ConvertValueToInt_Private_Static_Int32_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlIntAttributeDescription>.NativeClassPtr, 100667792);
		}

		// Token: 0x06002657 RID: 9815 RVA: 0x000B4FDC File Offset: 0x000B31DC
		public UxmlIntAttributeDescription(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BE4 RID: 3044
		// (get) Token: 0x06002658 RID: 9816 RVA: 0x00003789 File Offset: 0x00001989
		public override string defaultValueAsString
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x04001ADE RID: 6878
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001ADF RID: 6879
		private static readonly IntPtr NativeMethodInfoPtr_GetValueFromBag_Public_Virtual_Int32_IUxmlAttributes_CreationContext_0;

		// Token: 0x04001AE0 RID: 6880
		private static readonly IntPtr NativeMethodInfoPtr_TryGetValueFromBag_Public_Boolean_IUxmlAttributes_CreationContext_byref_Int32_0;

		// Token: 0x04001AE1 RID: 6881
		private static readonly IntPtr NativeMethodInfoPtr_ConvertValueToInt_Private_Static_Int32_String_Int32_0;

		// Token: 0x020002D4 RID: 724
		[ObfuscatedName("UnityEngine.UIElements.UxmlIntAttributeDescription/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique : Object
		{
			// Token: 0x06002659 RID: 9817 RVA: 0x000B4FE8 File Offset: 0x000B31E8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UxmlIntAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlIntAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600265A RID: 9818 RVA: 0x000B5034 File Offset: 0x000B3234
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 663240, XrefRangeEnd = 663241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _GetValueFromBag_b__3_0(string s, int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlIntAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique.NativeMethodInfoPtr__GetValueFromBag_b__3_0_Internal_Int32_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600265B RID: 9819 RVA: 0x000B50B0 File Offset: 0x000B32B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _TryGetValueFromBag_b__4_0(string s, int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlIntAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique.NativeMethodInfoPtr__TryGetValueFromBag_b__4_0_Internal_Int32_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600265C RID: 9820 RVA: 0x000B512C File Offset: 0x000B332C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique()
			{
				Il2CppClassPointerStore<UxmlIntAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UxmlIntAttributeDescription>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UxmlIntAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique>.NativeClassPtr);
				UxmlIntAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlIntAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique>.NativeClassPtr, "<>9");
				UxmlIntAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique.NativeFieldInfoPtr___9__3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlIntAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique>.NativeClassPtr, "<>9__3_0");
				UxmlIntAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique.NativeFieldInfoPtr___9__4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlIntAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique>.NativeClassPtr, "<>9__4_0");
				UxmlIntAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlIntAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique>.NativeClassPtr, 100667794);
				UxmlIntAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique.NativeMethodInfoPtr__GetValueFromBag_b__3_0_Internal_Int32_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlIntAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique>.NativeClassPtr, 100667795);
				UxmlIntAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique.NativeMethodInfoPtr__TryGetValueFromBag_b__4_0_Internal_Int32_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlIntAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique>.NativeClassPtr, 100667796);
			}

			// Token: 0x0600265D RID: 9821 RVA: 0x000022B4 File Offset: 0x000004B4
			public ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000BE5 RID: 3045
			// (get) Token: 0x0600265E RID: 9822 RVA: 0x000B51D0 File Offset: 0x000B33D0
			// (set) Token: 0x0600265F RID: 9823 RVA: 0x000B51FB File Offset: 0x000B33FB
			public unsafe static UxmlIntAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UxmlIntAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlIntAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UxmlIntAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000BE6 RID: 3046
			// (get) Token: 0x06002660 RID: 9824 RVA: 0x000B5210 File Offset: 0x000B3410
			// (set) Token: 0x06002661 RID: 9825 RVA: 0x000B523B File Offset: 0x000B343B
			public unsafe static Func<string, int, int> __9__3_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UxmlIntAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique.NativeFieldInfoPtr___9__3_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UxmlIntAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique.NativeFieldInfoPtr___9__3_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000BE7 RID: 3047
			// (get) Token: 0x06002662 RID: 9826 RVA: 0x000B5250 File Offset: 0x000B3450
			// (set) Token: 0x06002663 RID: 9827 RVA: 0x000B527B File Offset: 0x000B347B
			public unsafe static Func<string, int, int> __9__4_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UxmlIntAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique.NativeFieldInfoPtr___9__4_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UxmlIntAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInFu3StInUnique.NativeFieldInfoPtr___9__4_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001AE2 RID: 6882
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04001AE3 RID: 6883
			private static readonly IntPtr NativeFieldInfoPtr___9__3_0;

			// Token: 0x04001AE4 RID: 6884
			private static readonly IntPtr NativeFieldInfoPtr___9__4_0;

			// Token: 0x04001AE5 RID: 6885
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001AE6 RID: 6886
			private static readonly IntPtr NativeMethodInfoPtr__GetValueFromBag_b__3_0_Internal_Int32_String_Int32_0;

			// Token: 0x04001AE7 RID: 6887
			private static readonly IntPtr NativeMethodInfoPtr__TryGetValueFromBag_b__4_0_Internal_Int32_String_Int32_0;
		}

		// Token: 0x020002D5 RID: 725
		[Serializable]
		public sealed class <>c
		{
		}
	}
}
