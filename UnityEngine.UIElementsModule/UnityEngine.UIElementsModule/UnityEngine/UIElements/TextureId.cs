using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200025C RID: 604
	[StructLayout(2)]
	public struct TextureId
	{
		// Token: 0x06001F4C RID: 8012 RVA: 0x00092B80 File Offset: 0x00090D80
		[CallerCount(0)]
		public unsafe TextureId(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureId.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x06001F4D RID: 8013 RVA: 0x00092BC8 File Offset: 0x00090DC8
		public unsafe int index
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 654535, RefRangeEnd = 654537, XrefRangeStart = 654535, XrefRangeEnd = 654535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureId.NativeMethodInfoPtr_get_index_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F4E RID: 8014 RVA: 0x00092C0C File Offset: 0x00090E0C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 654540, RefRangeEnd = 654542, XrefRangeStart = 654537, XrefRangeEnd = 654540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float ConvertToGpu()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureId.NativeMethodInfoPtr_ConvertToGpu_Public_Single_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F4F RID: 8015 RVA: 0x00092C50 File Offset: 0x00090E50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 654542, XrefRangeEnd = 654547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureId.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F50 RID: 8016 RVA: 0x00092CA8 File Offset: 0x00090EA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 654547, XrefRangeEnd = 654548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureId.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F51 RID: 8017 RVA: 0x00092CEC File Offset: 0x00090EEC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 654548, RefRangeEnd = 654552, XrefRangeStart = 654548, XrefRangeEnd = 654548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(TextureId left, TextureId right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref left;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureId.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_TextureId_TextureId_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F52 RID: 8018 RVA: 0x00092D54 File Offset: 0x00090F54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 654552, XrefRangeEnd = 654555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(TextureId left, TextureId right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref left;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureId.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_TextureId_TextureId_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F53 RID: 8019 RVA: 0x00092DBC File Offset: 0x00090FBC
		// Note: this type is marked as 'beforefieldinit'.
		static TextureId()
		{
			Il2CppClassPointerStore<TextureId>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TextureId");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextureId>.NativeClassPtr);
			TextureId.NativeFieldInfoPtr_m_Index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureId>.NativeClassPtr, "m_Index");
			TextureId.NativeFieldInfoPtr_invalid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureId>.NativeClassPtr, "invalid");
			TextureId.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureId>.NativeClassPtr, 100666889);
			TextureId.NativeMethodInfoPtr_get_index_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureId>.NativeClassPtr, 100666890);
			TextureId.NativeMethodInfoPtr_ConvertToGpu_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureId>.NativeClassPtr, 100666891);
			TextureId.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureId>.NativeClassPtr, 100666892);
			TextureId.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureId>.NativeClassPtr, 100666893);
			TextureId.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_TextureId_TextureId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureId>.NativeClassPtr, 100666894);
			TextureId.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_TextureId_TextureId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureId>.NativeClassPtr, 100666895);
		}

		// Token: 0x06001F54 RID: 8020 RVA: 0x00092EA0 File Offset: 0x000910A0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextureId>.NativeClassPtr, ref this));
		}

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x06001F55 RID: 8021 RVA: 0x00092EB4 File Offset: 0x000910B4
		// (set) Token: 0x06001F56 RID: 8022 RVA: 0x00092ED2 File Offset: 0x000910D2
		public unsafe static TextureId invalid
		{
			get
			{
				TextureId textureId;
				IL2CPP.il2cpp_field_static_get_value(TextureId.NativeFieldInfoPtr_invalid, (void*)(&textureId));
				return textureId;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureId.NativeFieldInfoPtr_invalid, (void*)(&value));
			}
		}

		// Token: 0x06001F57 RID: 8023 RVA: 0x00092EE4 File Offset: 0x000910E4
		public bool Equals(TextureId other)
		{
			return this.m_Index == other.m_Index;
		}

		// Token: 0x04001573 RID: 5491
		private static readonly IntPtr NativeFieldInfoPtr_m_Index;

		// Token: 0x04001574 RID: 5492
		private static readonly IntPtr NativeFieldInfoPtr_invalid;

		// Token: 0x04001575 RID: 5493
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04001576 RID: 5494
		private static readonly IntPtr NativeMethodInfoPtr_get_index_Public_get_Int32_0;

		// Token: 0x04001577 RID: 5495
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToGpu_Public_Single_0;

		// Token: 0x04001578 RID: 5496
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001579 RID: 5497
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x0400157A RID: 5498
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_TextureId_TextureId_0;

		// Token: 0x0400157B RID: 5499
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_TextureId_TextureId_0;

		// Token: 0x0400157C RID: 5500
		[FieldOffset(0)]
		public readonly int m_Index;
	}
}
