using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020002CD RID: 717
	public class UxmlStringAttributeDescription : TypedUxmlAttributeDescription<string>
	{
		// Token: 0x06002635 RID: 9781 RVA: 0x000B46F8 File Offset: 0x000B28F8
		[CallerCount(30)]
		[CachedScanResults(RefRangeStart = 663134, RefRangeEnd = 663164, XrefRangeStart = 663121, XrefRangeEnd = 663134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UxmlStringAttributeDescription()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UxmlStringAttributeDescription>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlStringAttributeDescription.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002636 RID: 9782 RVA: 0x000B4744 File Offset: 0x000B2944
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 663164, XrefRangeEnd = 663183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetValueFromBag(IUxmlAttributes bag, CreationContext cc)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UxmlStringAttributeDescription.NativeMethodInfoPtr_GetValueFromBag_Public_Virtual_String_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002637 RID: 9783 RVA: 0x000B47D0 File Offset: 0x000B29D0
		// Note: this type is marked as 'beforefieldinit'.
		static UxmlStringAttributeDescription()
		{
			Il2CppClassPointerStore<UxmlStringAttributeDescription>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "UxmlStringAttributeDescription");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UxmlStringAttributeDescription>.NativeClassPtr);
			UxmlStringAttributeDescription.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlStringAttributeDescription>.NativeClassPtr, 100667778);
			UxmlStringAttributeDescription.NativeMethodInfoPtr_GetValueFromBag_Public_Virtual_String_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlStringAttributeDescription>.NativeClassPtr, 100667779);
		}

		// Token: 0x06002638 RID: 9784 RVA: 0x000B4828 File Offset: 0x000B2A28
		public UxmlStringAttributeDescription(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BDE RID: 3038
		// (get) Token: 0x06002639 RID: 9785 RVA: 0x00003789 File Offset: 0x00001989
		public override string defaultValueAsString
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x0600263A RID: 9786 RVA: 0x00003789 File Offset: 0x00001989
		public bool TryGetValueFromBag(IUxmlAttributes bag, CreationContext cc, ref string value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04001AD1 RID: 6865
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001AD2 RID: 6866
		private static readonly IntPtr NativeMethodInfoPtr_GetValueFromBag_Public_Virtual_String_IUxmlAttributes_CreationContext_0;

		// Token: 0x020002CE RID: 718
		[ObfuscatedName("UnityEngine.UIElements.UxmlStringAttributeDescription/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu3StStStUnique : Object
		{
			// Token: 0x0600263B RID: 9787 RVA: 0x000B4834 File Offset: 0x000B2A34
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu3StStStUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UxmlStringAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StStStUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlStringAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StStStUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600263C RID: 9788 RVA: 0x000B4880 File Offset: 0x000B2A80
			[CallerCount(0)]
			public unsafe string _GetValueFromBag_b__3_0(string s, string t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlStringAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StStStUnique.NativeMethodInfoPtr__GetValueFromBag_b__3_0_Internal_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0600263D RID: 9789 RVA: 0x000B48FC File Offset: 0x000B2AFC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu3StStStUnique()
			{
				Il2CppClassPointerStore<UxmlStringAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StStStUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UxmlStringAttributeDescription>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UxmlStringAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StStStUnique>.NativeClassPtr);
				UxmlStringAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StStStUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlStringAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StStStUnique>.NativeClassPtr, "<>9");
				UxmlStringAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StStStUnique.NativeFieldInfoPtr___9__3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlStringAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StStStUnique>.NativeClassPtr, "<>9__3_0");
				UxmlStringAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StStStUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlStringAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StStStUnique>.NativeClassPtr, 100667781);
				UxmlStringAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StStStUnique.NativeMethodInfoPtr__GetValueFromBag_b__3_0_Internal_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlStringAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StStStUnique>.NativeClassPtr, 100667782);
			}

			// Token: 0x0600263E RID: 9790 RVA: 0x000022B4 File Offset: 0x000004B4
			public ObjectCompilerGeneratedNPrivateSealedObFu3StStStUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000BDF RID: 3039
			// (get) Token: 0x0600263F RID: 9791 RVA: 0x000B4978 File Offset: 0x000B2B78
			// (set) Token: 0x06002640 RID: 9792 RVA: 0x000B49A3 File Offset: 0x000B2BA3
			public unsafe static UxmlStringAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StStStUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UxmlStringAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StStStUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlStringAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StStStUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UxmlStringAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StStStUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000BE0 RID: 3040
			// (get) Token: 0x06002641 RID: 9793 RVA: 0x000B49B8 File Offset: 0x000B2BB8
			// (set) Token: 0x06002642 RID: 9794 RVA: 0x000B49E3 File Offset: 0x000B2BE3
			public unsafe static Func<string, string, string> __9__3_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UxmlStringAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StStStUnique.NativeFieldInfoPtr___9__3_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UxmlStringAttributeDescription.ObjectCompilerGeneratedNPrivateSealedObFu3StStStUnique.NativeFieldInfoPtr___9__3_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001AD3 RID: 6867
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04001AD4 RID: 6868
			private static readonly IntPtr NativeFieldInfoPtr___9__3_0;

			// Token: 0x04001AD5 RID: 6869
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001AD6 RID: 6870
			private static readonly IntPtr NativeMethodInfoPtr__GetValueFromBag_b__3_0_Internal_String_String_String_0;
		}

		// Token: 0x020002CF RID: 719
		[Serializable]
		public sealed class <>c
		{
		}
	}
}
