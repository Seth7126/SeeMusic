using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Xml;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x02000137 RID: 311
	public class XmlDeclarationWrapper : XmlNodeWrapper
	{
		// Token: 0x06000FEE RID: 4078 RVA: 0x0005A770 File Offset: 0x00058970
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlDeclarationWrapper(XmlDeclaration declaration)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlDeclarationWrapper>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(declaration);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDeclarationWrapper.NativeMethodInfoPtr__ctor_Public_Void_XmlDeclaration_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06000FEF RID: 4079 RVA: 0x0005A7D4 File Offset: 0x000589D4
		public unsafe virtual string Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDeclarationWrapper.NativeMethodInfoPtr_get_Version_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06000FF0 RID: 4080 RVA: 0x0005A820 File Offset: 0x00058A20
		public unsafe virtual string Encoding
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDeclarationWrapper.NativeMethodInfoPtr_get_Encoding_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06000FF1 RID: 4081 RVA: 0x0005A86C File Offset: 0x00058A6C
		public unsafe virtual string Standalone
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDeclarationWrapper.NativeMethodInfoPtr_get_Standalone_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000FF2 RID: 4082 RVA: 0x0005A8B8 File Offset: 0x00058AB8
		// Note: this type is marked as 'beforefieldinit'.
		static XmlDeclarationWrapper()
		{
			Il2CppClassPointerStore<XmlDeclarationWrapper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Converters", "XmlDeclarationWrapper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlDeclarationWrapper>.NativeClassPtr);
			XmlDeclarationWrapper.NativeFieldInfoPtr__declaration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDeclarationWrapper>.NativeClassPtr, "_declaration");
			XmlDeclarationWrapper.NativeMethodInfoPtr__ctor_Public_Void_XmlDeclaration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDeclarationWrapper>.NativeClassPtr, 100665490);
			XmlDeclarationWrapper.NativeMethodInfoPtr_get_Version_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDeclarationWrapper>.NativeClassPtr, 100665491);
			XmlDeclarationWrapper.NativeMethodInfoPtr_get_Encoding_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDeclarationWrapper>.NativeClassPtr, 100665492);
			XmlDeclarationWrapper.NativeMethodInfoPtr_get_Standalone_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDeclarationWrapper>.NativeClassPtr, 100665493);
		}

		// Token: 0x06000FF3 RID: 4083 RVA: 0x0005A4A4 File Offset: 0x000586A4
		public XmlDeclarationWrapper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06000FF4 RID: 4084 RVA: 0x0005A94C File Offset: 0x00058B4C
		// (set) Token: 0x06000FF5 RID: 4085 RVA: 0x0005A980 File Offset: 0x00058B80
		public unsafe XmlDeclaration _declaration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDeclarationWrapper.NativeFieldInfoPtr__declaration);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlDeclaration>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDeclarationWrapper.NativeFieldInfoPtr__declaration), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000C3C RID: 3132
		private static readonly IntPtr NativeFieldInfoPtr__declaration;

		// Token: 0x04000C3D RID: 3133
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XmlDeclaration_0;

		// Token: 0x04000C3E RID: 3134
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000C3F RID: 3135
		private static readonly IntPtr NativeMethodInfoPtr_get_Encoding_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000C40 RID: 3136
		private static readonly IntPtr NativeMethodInfoPtr_get_Standalone_Public_Virtual_Final_New_get_String_0;
	}
}
