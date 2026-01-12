using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020002D6 RID: 726
	public class UxmlLongAttributeDescription : TypedUxmlAttributeDescription<long>
	{
		// Token: 0x06002664 RID: 9828 RVA: 0x000B5290 File Offset: 0x000B3490
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 663318, RefRangeEnd = 663321, XrefRangeStart = 663308, XrefRangeEnd = 663318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UxmlLongAttributeDescription()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UxmlLongAttributeDescription>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlLongAttributeDescription.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002665 RID: 9829 RVA: 0x000B52DC File Offset: 0x000B34DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 663321, XrefRangeEnd = 663340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override long GetValueFromBag(IUxmlAttributes bag, CreationContext cc)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UxmlLongAttributeDescription.NativeMethodInfoPtr_GetValueFromBag_Public_Virtual_Int64_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002666 RID: 9830 RVA: 0x000B536C File Offset: 0x000B356C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 663340, XrefRangeEnd = 663341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long ConvertValueToLong(string v, long defaultValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(v);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlLongAttributeDescription.NativeMethodInfoPtr_ConvertValueToLong_Private_Static_Int64_String_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002667 RID: 9831 RVA: 0x000B53D8 File Offset: 0x000B35D8
		// Note: this type is marked as 'beforefieldinit'.
		static UxmlLongAttributeDescription()
		{
			Il2CppClassPointerStore<UxmlLongAttributeDescription>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "UxmlLongAttributeDescription");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UxmlLongAttributeDescription>.NativeClassPtr);
			UxmlLongAttributeDescription.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlLongAttributeDescription>.NativeClassPtr, 100667797);
			UxmlLongAttributeDescription.NativeMethodInfoPtr_GetValueFromBag_Public_Virtual_Int64_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlLongAttributeDescription>.NativeClassPtr, 100667798);
			UxmlLongAttributeDescription.NativeMethodInfoPtr_ConvertValueToLong_Private_Static_Int64_String_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlLongAttributeDescription>.NativeClassPtr, 100667799);
		}

		// Token: 0x06002668 RID: 9832 RVA: 0x000B5444 File Offset: 0x000B3644
		public UxmlLongAttributeDescription(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BE8 RID: 3048
		// (get) Token: 0x06002669 RID: 9833 RVA: 0x00003789 File Offset: 0x00001989
		public override string defaultValueAsString
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x0600266A RID: 9834 RVA: 0x00003789 File Offset: 0x00001989
		public bool TryGetValueFromBag(IUxmlAttributes bag, CreationContext cc, ref long value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04001AE8 RID: 6888
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001AE9 RID: 6889
		private static readonly IntPtr NativeMethodInfoPtr_GetValueFromBag_Public_Virtual_Int64_IUxmlAttributes_CreationContext_0;

		// Token: 0x04001AEA RID: 6890
		private static readonly IntPtr NativeMethodInfoPtr_ConvertValueToLong_Private_Static_Int64_String_Int64_0;

		// Token: 0x020002D7 RID: 727
		[ObfuscatedName("UnityEngine.UIElements.UxmlLongAttributeDescription/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu3StInInUnique : Object
		{
			// Token: 0x0600266B RID: 9835 RVA: 0x000B5450 File Offset: 0x000B3650
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu3StInInUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UxmlLongAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlLongAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600266C RID: 9836 RVA: 0x000B549C File Offset: 0x000B369C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 663307, XrefRangeEnd = 663308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe long _GetValueFromBag_b__3_0(string s, long l)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref l;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlLongAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInUnique.NativeMethodInfoPtr__GetValueFromBag_b__3_0_Internal_Int64_String_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600266D RID: 9837 RVA: 0x000B5518 File Offset: 0x000B3718
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu3StInInUnique()
			{
				Il2CppClassPointerStore<UxmlLongAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UxmlLongAttributeDescription>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UxmlLongAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInUnique>.NativeClassPtr);
				UxmlLongAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlLongAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInUnique>.NativeClassPtr, "<>9");
				UxmlLongAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInUnique.NativeFieldInfoPtr___9__3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlLongAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInUnique>.NativeClassPtr, "<>9__3_0");
				UxmlLongAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlLongAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInUnique>.NativeClassPtr, 100667801);
				UxmlLongAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInUnique.NativeMethodInfoPtr__GetValueFromBag_b__3_0_Internal_Int64_String_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlLongAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInUnique>.NativeClassPtr, 100667802);
			}

			// Token: 0x0600266E RID: 9838 RVA: 0x000022B4 File Offset: 0x000004B4
			public ObjectCompilerGeneratedNPrivateSealedObFu3StInInUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000BE9 RID: 3049
			// (get) Token: 0x0600266F RID: 9839 RVA: 0x000B5594 File Offset: 0x000B3794
			// (set) Token: 0x06002670 RID: 9840 RVA: 0x000B55BF File Offset: 0x000B37BF
			public unsafe static UxmlLongAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UxmlLongAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlLongAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UxmlLongAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000BEA RID: 3050
			// (get) Token: 0x06002671 RID: 9841 RVA: 0x000B55D4 File Offset: 0x000B37D4
			// (set) Token: 0x06002672 RID: 9842 RVA: 0x000B55FF File Offset: 0x000B37FF
			public unsafe static Func<string, long, long> __9__3_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UxmlLongAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInUnique.NativeFieldInfoPtr___9__3_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, long, long>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UxmlLongAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StInInUnique.NativeFieldInfoPtr___9__3_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001AEB RID: 6891
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04001AEC RID: 6892
			private static readonly IntPtr NativeFieldInfoPtr___9__3_0;

			// Token: 0x04001AED RID: 6893
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001AEE RID: 6894
			private static readonly IntPtr NativeMethodInfoPtr__GetValueFromBag_b__3_0_Internal_Int64_String_Int64_0;
		}

		// Token: 0x020002D8 RID: 728
		[Serializable]
		public sealed class <>c
		{
		}
	}
}
