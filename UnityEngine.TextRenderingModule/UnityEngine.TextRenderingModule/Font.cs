using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000011 RID: 17
	public sealed class Font : Object
	{
		// Token: 0x0600007D RID: 125 RVA: 0x00004450 File Offset: 0x00002650
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1178582, RefRangeEnd = 1178584, XrefRangeStart = 1178573, XrefRangeEnd = 1178582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_textureRebuilt(Action<Font> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Font.NativeMethodInfoPtr_add_textureRebuilt_Public_Static_add_Void_Action_1_Font_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600007E RID: 126 RVA: 0x0000449C File Offset: 0x0000269C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1178593, RefRangeEnd = 1178595, XrefRangeStart = 1178584, XrefRangeEnd = 1178593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_textureRebuilt(Action<Font> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Font.NativeMethodInfoPtr_remove_textureRebuilt_Public_Static_rem_Void_Action_1_Font_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600007F RID: 127 RVA: 0x000044E8 File Offset: 0x000026E8
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00004A46 File Offset: 0x00002C46
		public unsafe Material material
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1178597, RefRangeEnd = 1178602, XrefRangeStart = 1178595, XrefRangeEnd = 1178597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Font.NativeMethodInfoPtr_get_material_Public_get_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
			set
			{
				Font.set_materialDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00004540 File Offset: 0x00002740
		public unsafe bool dynamic
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1178604, RefRangeEnd = 1178606, XrefRangeStart = 1178602, XrefRangeEnd = 1178604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Font.NativeMethodInfoPtr_get_dynamic_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000081 RID: 129 RVA: 0x00004590 File Offset: 0x00002790
		public unsafe int fontSize
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1178608, RefRangeEnd = 1178610, XrefRangeStart = 1178606, XrefRangeEnd = 1178608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Font.NativeMethodInfoPtr_get_fontSize_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000045E0 File Offset: 0x000027E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1178610, XrefRangeEnd = 1178616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Font()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Font>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Font.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000462C File Offset: 0x0000282C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1178616, XrefRangeEnd = 1178618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeTextureRebuilt_Internal(Font font)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(font);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Font.NativeMethodInfoPtr_InvokeTextureRebuilt_Internal_Internal_Static_Void_Font_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00004678 File Offset: 0x00002878
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1178620, RefRangeEnd = 1178623, XrefRangeStart = 1178618, XrefRangeEnd = 1178620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasCharacter(char c)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Font.NativeMethodInfoPtr_HasCharacter_Public_Boolean_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000046DC File Offset: 0x000028DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1178623, XrefRangeEnd = 1178625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasCharacter(int c)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Font.NativeMethodInfoPtr_HasCharacter_Private_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00004740 File Offset: 0x00002940
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1178625, XrefRangeEnd = 1178627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_CreateFont(Font self, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(self);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Font.NativeMethodInfoPtr_Internal_CreateFont_Private_Static_Void_Font_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000047A4 File Offset: 0x000029A4
		// Note: this type is marked as 'beforefieldinit'.
		static Font()
		{
			Il2CppClassPointerStore<Font>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextRenderingModule.dll", "UnityEngine", "Font");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Font>.NativeClassPtr);
			Font.NativeFieldInfoPtr_textureRebuilt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Font>.NativeClassPtr, "textureRebuilt");
			Font.NativeFieldInfoPtr_m_FontTextureRebuildCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Font>.NativeClassPtr, "m_FontTextureRebuildCallback");
			Font.NativeMethodInfoPtr_add_textureRebuilt_Public_Static_add_Void_Action_1_Font_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Font>.NativeClassPtr, 100663332);
			Font.NativeMethodInfoPtr_remove_textureRebuilt_Public_Static_rem_Void_Action_1_Font_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Font>.NativeClassPtr, 100663333);
			Font.NativeMethodInfoPtr_get_material_Public_get_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Font>.NativeClassPtr, 100663334);
			Font.NativeMethodInfoPtr_get_dynamic_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Font>.NativeClassPtr, 100663335);
			Font.NativeMethodInfoPtr_get_fontSize_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Font>.NativeClassPtr, 100663336);
			Font.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Font>.NativeClassPtr, 100663337);
			Font.NativeMethodInfoPtr_InvokeTextureRebuilt_Internal_Internal_Static_Void_Font_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Font>.NativeClassPtr, 100663338);
			Font.NativeMethodInfoPtr_HasCharacter_Public_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Font>.NativeClassPtr, 100663339);
			Font.NativeMethodInfoPtr_HasCharacter_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Font>.NativeClassPtr, 100663340);
			Font.NativeMethodInfoPtr_Internal_CreateFont_Private_Static_Void_Font_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Font>.NativeClassPtr, 100663341);
			Font.set_materialDelegateField = IL2CPP.ResolveICall<Font.set_materialDelegate>("UnityEngine.Font::set_material");
			Font.get_fontNamesDelegateField = IL2CPP.ResolveICall<Font.get_fontNamesDelegate>("UnityEngine.Font::get_fontNames");
			Font.set_fontNamesDelegateField = IL2CPP.ResolveICall<Font.set_fontNamesDelegate>("UnityEngine.Font::set_fontNames");
			Font.get_ascentDelegateField = IL2CPP.ResolveICall<Font.get_ascentDelegate>("UnityEngine.Font::get_ascent");
			Font.get_characterInfoDelegateField = IL2CPP.ResolveICall<Font.get_characterInfoDelegate>("UnityEngine.Font::get_characterInfo");
			Font.set_characterInfoDelegateField = IL2CPP.ResolveICall<Font.set_characterInfoDelegate>("UnityEngine.Font::set_characterInfo");
			Font.get_lineHeightDelegateField = IL2CPP.ResolveICall<Font.get_lineHeightDelegate>("UnityEngine.Font::get_lineHeight");
			Font.GetDefaultDelegateField = IL2CPP.ResolveICall<Font.GetDefaultDelegate>("UnityEngine.Font::GetDefault");
			Font.GetOSInstalledFontNamesDelegateField = IL2CPP.ResolveICall<Font.GetOSInstalledFontNamesDelegate>("UnityEngine.Font::GetOSInstalledFontNames");
			Font.GetPathsToOSFontsDelegateField = IL2CPP.ResolveICall<Font.GetPathsToOSFontsDelegate>("UnityEngine.Font::GetPathsToOSFonts");
			Font.Internal_CreateFontFromPathDelegateField = IL2CPP.ResolveICall<Font.Internal_CreateFontFromPathDelegate>("UnityEngine.Font::Internal_CreateFontFromPath");
			Font.Internal_CreateDynamicFontDelegateField = IL2CPP.ResolveICall<Font.Internal_CreateDynamicFontDelegate>("UnityEngine.Font::Internal_CreateDynamicFont");
			Font.GetCharacterInfoDelegateField = IL2CPP.ResolveICall<Font.GetCharacterInfoDelegate>("UnityEngine.Font::GetCharacterInfo");
			Font.RequestCharactersInTextureDelegateField = IL2CPP.ResolveICall<Font.RequestCharactersInTextureDelegate>("UnityEngine.Font::RequestCharactersInTexture");
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00004996 File Offset: 0x00002B96
		public Font(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000089 RID: 137 RVA: 0x000049A0 File Offset: 0x00002BA0
		// (set) Token: 0x0600008A RID: 138 RVA: 0x000049CB File Offset: 0x00002BCB
		public unsafe static Action<Font> textureRebuilt
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Font.NativeFieldInfoPtr_textureRebuilt, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Font>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Font.NativeFieldInfoPtr_textureRebuilt, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600008B RID: 139 RVA: 0x000049E0 File Offset: 0x00002BE0
		// (set) Token: 0x0600008C RID: 140 RVA: 0x00004A14 File Offset: 0x00002C14
		public unsafe Font.FontTextureRebuildCallback m_FontTextureRebuildCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Font.NativeFieldInfoPtr_m_FontTextureRebuildCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Font.FontTextureRebuildCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Font.NativeFieldInfoPtr_m_FontTextureRebuildCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00004A39 File Offset: 0x00002C39
		public void add_m_FontTextureRebuildCallback(Font.FontTextureRebuildCallback value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00004A39 File Offset: 0x00002C39
		public void remove_m_FontTextureRebuildCallback(Font.FontTextureRebuildCallback value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00004A64 File Offset: 0x00002C64
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00004A99 File Offset: 0x00002C99
		public Il2CppStringArray fontNames
		{
			get
			{
				IntPtr intPtr = Font.get_fontNamesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				Font.set_fontNamesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00004AB4 File Offset: 0x00002CB4
		public int ascent
		{
			get
			{
				return Font.get_ascentDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00004AC8 File Offset: 0x00002CC8
		// (set) Token: 0x06000094 RID: 148 RVA: 0x00004AFD File Offset: 0x00002CFD
		public Il2CppStructArray<CharacterInfo> characterInfo
		{
			get
			{
				IntPtr intPtr = Font.get_characterInfoDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<CharacterInfo>>(intPtr2) : null;
			}
			set
			{
				Font.set_characterInfoDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00004B18 File Offset: 0x00002D18
		public int lineHeight
		{
			get
			{
				return Font.get_lineHeightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00004B2C File Offset: 0x00002D2C
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00004B44 File Offset: 0x00002D44
		public Font.FontTextureRebuildCallback textureRebuildCallback
		{
			get
			{
				return this.m_FontTextureRebuildCallback;
			}
			set
			{
				this.m_FontTextureRebuildCallback = value;
			}
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00004B50 File Offset: 0x00002D50
		public static Font CreateDynamicFontFromOSFont(string fontname, int size)
		{
			Il2CppReferenceArray<string> il2CppReferenceArray = new Il2CppReferenceArray<string>(1L);
			il2CppReferenceArray[0] = fontname;
			return new Font(il2CppReferenceArray, size);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00004B74 File Offset: 0x00002D74
		public static Font CreateDynamicFontFromOSFont(Il2CppStringArray fontnames, int size)
		{
			return new Font(fontnames, size);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00004B90 File Offset: 0x00002D90
		public static int GetMaxVertsForString(string str)
		{
			return str.Length * 4 + 4;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00004BAC File Offset: 0x00002DAC
		public static Font GetDefault()
		{
			IntPtr intPtr = Font.GetDefaultDelegateField();
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Font>(intPtr2) : null;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00004BDC File Offset: 0x00002DDC
		public static Il2CppStringArray GetOSInstalledFontNames()
		{
			IntPtr intPtr = Font.GetOSInstalledFontNamesDelegateField();
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00004C0C File Offset: 0x00002E0C
		public static Il2CppStringArray GetPathsToOSFonts()
		{
			IntPtr intPtr = Font.GetPathsToOSFontsDelegateField();
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00004C3B File Offset: 0x00002E3B
		public static void Internal_CreateFontFromPath(Font self, string fontPath)
		{
			Font.Internal_CreateFontFromPathDelegateField(IL2CPP.Il2CppObjectBaseToPtr(self), IL2CPP.ManagedStringToIl2Cpp(fontPath));
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00004C59 File Offset: 0x00002E59
		public static void Internal_CreateDynamicFont(Font self, Il2CppStringArray _names, int size)
		{
			Font.Internal_CreateDynamicFontDelegateField(IL2CPP.Il2CppObjectBaseToPtr(self), IL2CPP.Il2CppObjectBaseToPtr(_names), size);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00004C7B File Offset: 0x00002E7B
		public bool GetCharacterInfo(char ch, out CharacterInfo info, int size, FontStyle style)
		{
			return Font.GetCharacterInfoDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ch, out info, size, style);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00004CA0 File Offset: 0x00002EA0
		public bool GetCharacterInfo(char ch, out CharacterInfo info, int size)
		{
			return this.GetCharacterInfo(ch, out info, size, FontStyle.Normal);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00004CBC File Offset: 0x00002EBC
		public bool GetCharacterInfo(char ch, out CharacterInfo info)
		{
			return this.GetCharacterInfo(ch, out info, 0, FontStyle.Normal);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00004CD8 File Offset: 0x00002ED8
		public void RequestCharactersInTexture(string characters, int size, FontStyle style)
		{
			Font.RequestCharactersInTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(characters), size, style);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00004CFB File Offset: 0x00002EFB
		public void RequestCharactersInTexture(string characters, int size)
		{
			this.RequestCharactersInTexture(characters, size, FontStyle.Normal);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00004D08 File Offset: 0x00002F08
		public void RequestCharactersInTexture(string characters)
		{
			this.RequestCharactersInTexture(characters, 0, FontStyle.Normal);
		}

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeFieldInfoPtr_textureRebuilt;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeFieldInfoPtr_m_FontTextureRebuildCallback;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeMethodInfoPtr_add_textureRebuilt_Public_Static_add_Void_Action_1_Font_0;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeMethodInfoPtr_remove_textureRebuilt_Public_Static_rem_Void_Action_1_Font_0;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeMethodInfoPtr_get_material_Public_get_Material_0;

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeMethodInfoPtr_get_dynamic_Public_get_Boolean_0;

		// Token: 0x04000084 RID: 132
		private static readonly IntPtr NativeMethodInfoPtr_get_fontSize_Public_get_Int32_0;

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeMethodInfoPtr_InvokeTextureRebuilt_Internal_Internal_Static_Void_Font_0;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeMethodInfoPtr_HasCharacter_Public_Boolean_Char_0;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeMethodInfoPtr_HasCharacter_Private_Boolean_Int32_0;

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeMethodInfoPtr_Internal_CreateFont_Private_Static_Void_Font_String_0;

		// Token: 0x0400008A RID: 138
		private static readonly Font.set_materialDelegate set_materialDelegateField;

		// Token: 0x0400008B RID: 139
		private static readonly Font.get_fontNamesDelegate get_fontNamesDelegateField;

		// Token: 0x0400008C RID: 140
		private static readonly Font.set_fontNamesDelegate set_fontNamesDelegateField;

		// Token: 0x0400008D RID: 141
		private static readonly Font.get_ascentDelegate get_ascentDelegateField;

		// Token: 0x0400008E RID: 142
		private static readonly Font.get_characterInfoDelegate get_characterInfoDelegateField;

		// Token: 0x0400008F RID: 143
		private static readonly Font.set_characterInfoDelegate set_characterInfoDelegateField;

		// Token: 0x04000090 RID: 144
		private static readonly Font.get_lineHeightDelegate get_lineHeightDelegateField;

		// Token: 0x04000091 RID: 145
		private static readonly Font.GetDefaultDelegate GetDefaultDelegateField;

		// Token: 0x04000092 RID: 146
		private static readonly Font.GetOSInstalledFontNamesDelegate GetOSInstalledFontNamesDelegateField;

		// Token: 0x04000093 RID: 147
		private static readonly Font.GetPathsToOSFontsDelegate GetPathsToOSFontsDelegateField;

		// Token: 0x04000094 RID: 148
		private static readonly Font.Internal_CreateFontFromPathDelegate Internal_CreateFontFromPathDelegateField;

		// Token: 0x04000095 RID: 149
		private static readonly Font.Internal_CreateDynamicFontDelegate Internal_CreateDynamicFontDelegateField;

		// Token: 0x04000096 RID: 150
		private static readonly Font.GetCharacterInfoDelegate GetCharacterInfoDelegateField;

		// Token: 0x04000097 RID: 151
		private static readonly Font.RequestCharactersInTextureDelegate RequestCharactersInTextureDelegateField;

		// Token: 0x02000012 RID: 18
		public sealed class FontTextureRebuildCallback : MulticastDelegate
		{
			// Token: 0x060000A6 RID: 166 RVA: 0x00004D18 File Offset: 0x00002F18
			[CallerCount(1182)]
			[CachedScanResults(RefRangeStart = 159423, RefRangeEnd = 160605, XrefRangeStart = 159423, XrefRangeEnd = 160605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FontTextureRebuildCallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Font.FontTextureRebuildCallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Font.FontTextureRebuildCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000A7 RID: 167 RVA: 0x00004D90 File Offset: 0x00002F90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Invoke()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Font.FontTextureRebuildCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000A8 RID: 168 RVA: 0x00004DD2 File Offset: 0x00002FD2
			// Note: this type is marked as 'beforefieldinit'.
			static FontTextureRebuildCallback()
			{
				Il2CppClassPointerStore<Font.FontTextureRebuildCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Font>.NativeClassPtr, "FontTextureRebuildCallback");
				Font.FontTextureRebuildCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Font.FontTextureRebuildCallback>.NativeClassPtr, 100663342);
				Font.FontTextureRebuildCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Font.FontTextureRebuildCallback>.NativeClassPtr, 100663343);
			}

			// Token: 0x060000A9 RID: 169 RVA: 0x00004E10 File Offset: 0x00003010
			public FontTextureRebuildCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060000AA RID: 170 RVA: 0x00004E19 File Offset: 0x00003019
			public static implicit operator Font.FontTextureRebuildCallback(Action A_0)
			{
				return DelegateSupport.ConvertDelegate<Font.FontTextureRebuildCallback>(A_0);
			}

			// Token: 0x060000AB RID: 171 RVA: 0x00004E21 File Offset: 0x00003021
			public static Font.FontTextureRebuildCallback operator +(Font.FontTextureRebuildCallback A_0, Font.FontTextureRebuildCallback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<Font.FontTextureRebuildCallback>();
			}

			// Token: 0x060000AC RID: 172 RVA: 0x00004E2F File Offset: 0x0000302F
			public static Font.FontTextureRebuildCallback operator -(Font.FontTextureRebuildCallback A_0, Font.FontTextureRebuildCallback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<Font.FontTextureRebuildCallback>();
				}
				return delegate2;
			}

			// Token: 0x04000098 RID: 152
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000099 RID: 153
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0;
		}

		// Token: 0x02000013 RID: 19
		// (Invoke) Token: 0x060000AE RID: 174
		private delegate void set_materialDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x060000B0 RID: 176
		private delegate IntPtr get_fontNamesDelegate(IntPtr @this);

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x060000B2 RID: 178
		private delegate void set_fontNamesDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x060000B4 RID: 180
		private delegate int get_ascentDelegate(IntPtr @this);

		// Token: 0x02000017 RID: 23
		// (Invoke) Token: 0x060000B6 RID: 182
		private delegate IntPtr get_characterInfoDelegate(IntPtr @this);

		// Token: 0x02000018 RID: 24
		// (Invoke) Token: 0x060000B8 RID: 184
		private delegate void set_characterInfoDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000019 RID: 25
		// (Invoke) Token: 0x060000BA RID: 186
		private delegate int get_lineHeightDelegate(IntPtr @this);

		// Token: 0x0200001A RID: 26
		// (Invoke) Token: 0x060000BC RID: 188
		private delegate IntPtr GetDefaultDelegate();

		// Token: 0x0200001B RID: 27
		// (Invoke) Token: 0x060000BE RID: 190
		private delegate IntPtr GetOSInstalledFontNamesDelegate();

		// Token: 0x0200001C RID: 28
		// (Invoke) Token: 0x060000C0 RID: 192
		private delegate IntPtr GetPathsToOSFontsDelegate();

		// Token: 0x0200001D RID: 29
		// (Invoke) Token: 0x060000C2 RID: 194
		private delegate void Internal_CreateFontFromPathDelegate(IntPtr self, IntPtr fontPath);

		// Token: 0x0200001E RID: 30
		// (Invoke) Token: 0x060000C4 RID: 196
		private delegate void Internal_CreateDynamicFontDelegate(IntPtr self, IntPtr _names, int size);

		// Token: 0x0200001F RID: 31
		// (Invoke) Token: 0x060000C6 RID: 198
		private delegate bool GetCharacterInfoDelegate(IntPtr @this, char ch, [Out] IntPtr info, int size, FontStyle style);

		// Token: 0x02000020 RID: 32
		// (Invoke) Token: 0x060000C8 RID: 200
		private delegate void RequestCharactersInTextureDelegate(IntPtr @this, IntPtr characters, int size, FontStyle style);
	}
}
