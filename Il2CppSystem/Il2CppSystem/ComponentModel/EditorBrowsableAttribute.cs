using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x02000280 RID: 640
	public sealed class EditorBrowsableAttribute : Attribute
	{
		// Token: 0x06002670 RID: 9840 RVA: 0x000BFB2C File Offset: 0x000BDD2C
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 606072, RefRangeEnd = 606099, XrefRangeStart = 606071, XrefRangeEnd = 606072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EditorBrowsableAttribute(EditorBrowsableState state)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EditorBrowsableAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EditorBrowsableAttribute.NativeMethodInfoPtr__ctor_Public_Void_EditorBrowsableState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002671 RID: 9841 RVA: 0x000BFB8C File Offset: 0x000BDD8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 606099, XrefRangeEnd = 606101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EditorBrowsableAttribute.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002672 RID: 9842 RVA: 0x000BFBF4 File Offset: 0x000BDDF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EditorBrowsableAttribute.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002673 RID: 9843 RVA: 0x000BFC44 File Offset: 0x000BDE44
		// Note: this type is marked as 'beforefieldinit'.
		static EditorBrowsableAttribute()
		{
			Il2CppClassPointerStore<EditorBrowsableAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "EditorBrowsableAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EditorBrowsableAttribute>.NativeClassPtr);
			EditorBrowsableAttribute.NativeFieldInfoPtr_browsableState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EditorBrowsableAttribute>.NativeClassPtr, "browsableState");
			EditorBrowsableAttribute.NativeMethodInfoPtr__ctor_Public_Void_EditorBrowsableState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EditorBrowsableAttribute>.NativeClassPtr, 100667854);
			EditorBrowsableAttribute.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EditorBrowsableAttribute>.NativeClassPtr, 100667855);
			EditorBrowsableAttribute.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EditorBrowsableAttribute>.NativeClassPtr, 100667856);
		}

		// Token: 0x06002674 RID: 9844 RVA: 0x00003353 File Offset: 0x00001553
		public EditorBrowsableAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C20 RID: 3104
		// (get) Token: 0x06002675 RID: 9845 RVA: 0x000BFCC4 File Offset: 0x000BDEC4
		// (set) Token: 0x06002676 RID: 9846 RVA: 0x000BFCEC File Offset: 0x000BDEEC
		public unsafe EditorBrowsableState browsableState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EditorBrowsableAttribute.NativeFieldInfoPtr_browsableState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EditorBrowsableAttribute.NativeFieldInfoPtr_browsableState)) = value;
			}
		}

		// Token: 0x04001EA7 RID: 7847
		private static readonly IntPtr NativeFieldInfoPtr_browsableState;

		// Token: 0x04001EA8 RID: 7848
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_EditorBrowsableState_0;

		// Token: 0x04001EA9 RID: 7849
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001EAA RID: 7850
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
	}
}
