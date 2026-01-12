using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

// Token: 0x02000242 RID: 578
[ObfuscatedName("<PrivateImplementationDetails>")]
public sealed class _PrivateImplementationDetails_ : Object
{
	// Token: 0x060068CF RID: 26831 RVA: 0x00236C18 File Offset: 0x00234E18
	[CallerCount(161)]
	[CachedScanResults(RefRangeStart = 244628, RefRangeEnd = 244789, XrefRangeStart = 244626, XrefRangeEnd = 244628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static uint ComputeStringHash(string s)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(global::_PrivateImplementationDetails_.NativeMethodInfoPtr_ComputeStringHash_Internal_Static_UInt32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060068D0 RID: 26832 RVA: 0x00236C70 File Offset: 0x00234E70
	// Note: this type is marked as 'beforefieldinit'.
	static _PrivateImplementationDetails_()
	{
		Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "<PrivateImplementationDetails>");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_01A65B0322575E87F278C17BD95767BAFA17201D1FF0A970797A4BC051991187 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "01A65B0322575E87F278C17BD95767BAFA17201D1FF0A970797A4BC051991187");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_0EBEEB28BBEE78B9A12CCA508C2FFB4ADFFDE0983AEC60457A6F4B2ACCB94757 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "0EBEEB28BBEE78B9A12CCA508C2FFB4ADFFDE0983AEC60457A6F4B2ACCB94757");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_1067EC685302D92956C9A2A3DFCBF7576F0A3013D0E84F611E64165DAC1F92A2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "1067EC685302D92956C9A2A3DFCBF7576F0A3013D0E84F611E64165DAC1F92A2");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_11242917A6908DA9B02894BEEFE9BD6C1EA9AB9F4E10DC72D3FDAA9785DCFAB7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "11242917A6908DA9B02894BEEFE9BD6C1EA9AB9F4E10DC72D3FDAA9785DCFAB7");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_14CA8D59DF30A74B63ABD78F5747B35D72B97C9592AB91A3CE5C9F3E694E74E5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "14CA8D59DF30A74B63ABD78F5747B35D72B97C9592AB91A3CE5C9F3E694E74E5");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_150ADF3B78070879338233DADB4D435F625DF7639EC57B790E06713A555CA9E5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "150ADF3B78070879338233DADB4D435F625DF7639EC57B790E06713A555CA9E5");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_166ED64AD55DA1373758C8365D71D3115CFA2C21A6904B055D68F4E7CBE12122 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "166ED64AD55DA1373758C8365D71D3115CFA2C21A6904B055D68F4E7CBE12122");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_19431BCEA58601E38F5D80999B735D529CA7EC294A8A3CC463E90E8BBBFB7199 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "19431BCEA58601E38F5D80999B735D529CA7EC294A8A3CC463E90E8BBBFB7199");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_1A7C8DC3280280AAB4B04657941E2261F8BD452F79F430A07BD1B4C14BA58B93 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "1A7C8DC3280280AAB4B04657941E2261F8BD452F79F430A07BD1B4C14BA58B93");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_26F224CD5D9CB5AE36B8767E877A0035B4713194CC32311EA1697EEFF50C71AB = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "26F224CD5D9CB5AE36B8767E877A0035B4713194CC32311EA1697EEFF50C71AB");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_312BC4C7256E0CB735D462954C5B8110B7D71835B0827B68B9BA013556A4EC48 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "312BC4C7256E0CB735D462954C5B8110B7D71835B0827B68B9BA013556A4EC48");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_31B73E648689B9DD93B0B426840C27135F65D125AEEC68D7D078ADEB6304D324 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "31B73E648689B9DD93B0B426840C27135F65D125AEEC68D7D078ADEB6304D324");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3981A8B4D7B4688FAE246263B44512D1738F5ED4B868734FA3A4C30AECAF57B2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "3981A8B4D7B4688FAE246263B44512D1738F5ED4B868734FA3A4C30AECAF57B2");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3A7A13EF620BA126582B20D7074231A0F4D14B6D170651EAD7A5CBA1F0B0F830 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "3A7A13EF620BA126582B20D7074231A0F4D14B6D170651EAD7A5CBA1F0B0F830");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3A9A1D6A7993E8151BD0D9DC622D6263BCEA0B210AAC2AB0A432AB4639CC7C1F = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "3A9A1D6A7993E8151BD0D9DC622D6263BCEA0B210AAC2AB0A432AB4639CC7C1F");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3C0347798D1904436CB9E33DAE0124510AA7E18F4241391E1821A82136C2CFE3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "3C0347798D1904436CB9E33DAE0124510AA7E18F4241391E1821A82136C2CFE3");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_414690C1EDD43034229489AB29A3D8E2D41AE89F59F905D0BB52A3E125774EAA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "414690C1EDD43034229489AB29A3D8E2D41AE89F59F905D0BB52A3E125774EAA");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_4C7E2B6EF6530C5F9B191FEEAF9D0EE86308E7EC2C3691CA0F528B8A4BB26510 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "4C7E2B6EF6530C5F9B191FEEAF9D0EE86308E7EC2C3691CA0F528B8A4BB26510");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_4C93A4EC918799ABD0D49D7E8714457A9B2BB2F35301005CFC5CB09B71EB89A0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "4C93A4EC918799ABD0D49D7E8714457A9B2BB2F35301005CFC5CB09B71EB89A0");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_602AF44A79E8DD2C3448620CE9F754724B6EBE4225F1203C70B118BDCE9985DC = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "602AF44A79E8DD2C3448620CE9F754724B6EBE4225F1203C70B118BDCE9985DC");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_60B965BB65E9656B7C430E76BFD1B84A57AA38A0D55D973D942479D398FA4B61 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "60B965BB65E9656B7C430E76BFD1B84A57AA38A0D55D973D942479D398FA4B61");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_675EF3EA363019FA0E2B3E855584AC17B0EF9E1CF3DCACFE9CBDD850B33964EF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "675EF3EA363019FA0E2B3E855584AC17B0EF9E1CF3DCACFE9CBDD850B33964EF");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6A0A9FD7AB248EF63E6C21240139B494356A3E07D90B482CE9FB09F141CCB579 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "6A0A9FD7AB248EF63E6C21240139B494356A3E07D90B482CE9FB09F141CCB579");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6F843C62E32429EB7FD833D30D454CA8EBD7BE4540D13DC270704D6426DB7EEB = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "6F843C62E32429EB7FD833D30D454CA8EBD7BE4540D13DC270704D6426DB7EEB");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_74B0FE229390D9CCB2FB31CA5E2117E1C1CC74BBA9CB5E9C81EBEEF5DBA28B6C = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "74B0FE229390D9CCB2FB31CA5E2117E1C1CC74BBA9CB5E9C81EBEEF5DBA28B6C");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_753D5E1ADA77B20B9959A1030B8E0BA5CF925F2881D3635C3F791E5A0AE0EEB1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "753D5E1ADA77B20B9959A1030B8E0BA5CF925F2881D3635C3F791E5A0AE0EEB1");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_7815BB712A6D8F7E2BFE959EC3578A069089E0C5B5A63CCDFAA953980B215B3E = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "7815BB712A6D8F7E2BFE959EC3578A069089E0C5B5A63CCDFAA953980B215B3E");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_80D1A9998DAD9BF080150E1938A1FA5C4CAB1B011207A41B269C7DB148CFF21B = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "80D1A9998DAD9BF080150E1938A1FA5C4CAB1B011207A41B269C7DB148CFF21B");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_8AFB64359493F2F6F2E53A7779F7E2E0A0C5B082F0169E3F1A82CE55E51B605F = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "8AFB64359493F2F6F2E53A7779F7E2E0A0C5B082F0169E3F1A82CE55E51B605F");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_903088B3ED84F3BC399E07866758BC1B0D48B07E259D87A04F62053B060DA9CD = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "903088B3ED84F3BC399E07866758BC1B0D48B07E259D87A04F62053B060DA9CD");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_94B32A0DD54D0AA9D39E3C1A06690550136C23DA388E8F92B1FB04644A854E0C = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "94B32A0DD54D0AA9D39E3C1A06690550136C23DA388E8F92B1FB04644A854E0C");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_95853D8881732E63777CF081EF757E3A1D025544145D488F88F1A2C2A6FCA008 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "95853D8881732E63777CF081EF757E3A1D025544145D488F88F1A2C2A6FCA008");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_9DB5F4A802E647884CB6AC842AA921531152C1EA28461A695F49291A6B66943F = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "9DB5F4A802E647884CB6AC842AA921531152C1EA28461A695F49291A6B66943F");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_A0F2B0EA91FC933B70E6B34E8A86F82FFB029DE52E4E48B264F08511F3196BEF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "A0F2B0EA91FC933B70E6B34E8A86F82FFB029DE52E4E48B264F08511F3196BEF");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_A88D999B2051A2E045CBAF94AAE2782E68B66E50FC685F462C43483120A4CEB4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "A88D999B2051A2E045CBAF94AAE2782E68B66E50FC685F462C43483120A4CEB4");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B8D8906AC56D792E6C9D398058B0693893A5E30FF78102DEE912F521FF78B132 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "B8D8906AC56D792E6C9D398058B0693893A5E30FF78102DEE912F521FF78B132");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B94D26CC74B3661C2F35A8D65F830F186E288414B1D13F5C0D78A6F6FDF0D88C = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "B94D26CC74B3661C2F35A8D65F830F186E288414B1D13F5C0D78A6F6FDF0D88C");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_BDFF4BF48DBC7214A392CF884F7F2A6073CCDB77CA3EB11BEBB93DA8ED8B2158 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "BDFF4BF48DBC7214A392CF884F7F2A6073CCDB77CA3EB11BEBB93DA8ED8B2158");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_C592C1F7EFCEE1A6044B88979FB26CC22D22E5B12039579EE5EF1765EFF6C580 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "C592C1F7EFCEE1A6044B88979FB26CC22D22E5B12039579EE5EF1765EFF6C580");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_CAE6939691EE17FA45FEAE4A731F612ED2C6DCC7CD35D1F0BE9E486FD960C9C9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "CAE6939691EE17FA45FEAE4A731F612ED2C6DCC7CD35D1F0BE9E486FD960C9C9");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_D10E3D59BD6AD5CB4BCB53B1A015C024866004634D836A94ABBBD127B2D2BF34 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "D10E3D59BD6AD5CB4BCB53B1A015C024866004634D836A94ABBBD127B2D2BF34");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_DFF88A40C6B25DC78B9940DEE88C8ACE92C192949231288E657194DE5C41591C = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "DFF88A40C6B25DC78B9940DEE88C8ACE92C192949231288E657194DE5C41591C");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_E0391ABAD1B2DD86133B863EAEAB420CE76146C55F93B98CFE2E3E212278B22E = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "E0391ABAD1B2DD86133B863EAEAB420CE76146C55F93B98CFE2E3E212278B22E");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F332C2A131A049FDC58629EC1C327578586C6CD7D2958B0983EA9CAE43470AF8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "F332C2A131A049FDC58629EC1C327578586C6CD7D2958B0983EA9CAE43470AF8");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F4D153737E81DDCFE5434FFEA76A58C5E9C789804D56FA67874BF2D3687B2BB1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "F4D153737E81DDCFE5434FFEA76A58C5E9C789804D56FA67874BF2D3687B2BB1");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F647826F7856AD0FC80E9AE54EA3D7C2EE375FAB1C45053A4B325E4751EFEBD3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "F647826F7856AD0FC80E9AE54EA3D7C2EE375FAB1C45053A4B325E4751EFEBD3");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F69AE5FA1B0683C4BF3EFAA06507D1A30F94E8AE3F1E87D87982A7BF7AF2CA9D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "F69AE5FA1B0683C4BF3EFAA06507D1A30F94E8AE3F1E87D87982A7BF7AF2CA9D");
		global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F6BB1294DA2F78CD935B01C7656280DF5EAA0439E9D97BC03775825A41A508E4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "F6BB1294DA2F78CD935B01C7656280DF5EAA0439E9D97BC03775825A41A508E4");
		global::_PrivateImplementationDetails_.NativeMethodInfoPtr_ComputeStringHash_Internal_Static_UInt32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, 100680466);
	}

	// Token: 0x060068D1 RID: 26833 RVA: 0x00003C40 File Offset: 0x00001E40
	public _PrivateImplementationDetails_(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170013A6 RID: 5030
	// (get) Token: 0x060068D2 RID: 26834 RVA: 0x0023706C File Offset: 0x0023526C
	// (set) Token: 0x060068D3 RID: 26835 RVA: 0x0023708A File Offset: 0x0023528A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 01A65B0322575E87F278C17BD95767BAFA17201D1FF0A970797A4BC051991187
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_01A65B0322575E87F278C17BD95767BAFA17201D1FF0A970797A4BC051991187, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_01A65B0322575E87F278C17BD95767BAFA17201D1FF0A970797A4BC051991187, (void*)(&value));
		}
	}

	// Token: 0x170013A7 RID: 5031
	// (get) Token: 0x060068D4 RID: 26836 RVA: 0x0023709C File Offset: 0x0023529C
	// (set) Token: 0x060068D5 RID: 26837 RVA: 0x002370BA File Offset: 0x002352BA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_144 0EBEEB28BBEE78B9A12CCA508C2FFB4ADFFDE0983AEC60457A6F4B2ACCB94757
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_144 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_0EBEEB28BBEE78B9A12CCA508C2FFB4ADFFDE0983AEC60457A6F4B2ACCB94757, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_0EBEEB28BBEE78B9A12CCA508C2FFB4ADFFDE0983AEC60457A6F4B2ACCB94757, (void*)(&value));
		}
	}

	// Token: 0x170013A8 RID: 5032
	// (get) Token: 0x060068D6 RID: 26838 RVA: 0x002370CC File Offset: 0x002352CC
	// (set) Token: 0x060068D7 RID: 26839 RVA: 0x002370EA File Offset: 0x002352EA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 1067EC685302D92956C9A2A3DFCBF7576F0A3013D0E84F611E64165DAC1F92A2
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_1067EC685302D92956C9A2A3DFCBF7576F0A3013D0E84F611E64165DAC1F92A2, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_1067EC685302D92956C9A2A3DFCBF7576F0A3013D0E84F611E64165DAC1F92A2, (void*)(&value));
		}
	}

	// Token: 0x170013A9 RID: 5033
	// (get) Token: 0x060068D8 RID: 26840 RVA: 0x002370FC File Offset: 0x002352FC
	// (set) Token: 0x060068D9 RID: 26841 RVA: 0x0023711A File Offset: 0x0023531A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 11242917A6908DA9B02894BEEFE9BD6C1EA9AB9F4E10DC72D3FDAA9785DCFAB7
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_11242917A6908DA9B02894BEEFE9BD6C1EA9AB9F4E10DC72D3FDAA9785DCFAB7, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_11242917A6908DA9B02894BEEFE9BD6C1EA9AB9F4E10DC72D3FDAA9785DCFAB7, (void*)(&value));
		}
	}

	// Token: 0x170013AA RID: 5034
	// (get) Token: 0x060068DA RID: 26842 RVA: 0x0023712C File Offset: 0x0023532C
	// (set) Token: 0x060068DB RID: 26843 RVA: 0x0023714A File Offset: 0x0023534A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_28 14CA8D59DF30A74B63ABD78F5747B35D72B97C9592AB91A3CE5C9F3E694E74E5
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_28 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_14CA8D59DF30A74B63ABD78F5747B35D72B97C9592AB91A3CE5C9F3E694E74E5, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_14CA8D59DF30A74B63ABD78F5747B35D72B97C9592AB91A3CE5C9F3E694E74E5, (void*)(&value));
		}
	}

	// Token: 0x170013AB RID: 5035
	// (get) Token: 0x060068DC RID: 26844 RVA: 0x0023715C File Offset: 0x0023535C
	// (set) Token: 0x060068DD RID: 26845 RVA: 0x0023717A File Offset: 0x0023537A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 150ADF3B78070879338233DADB4D435F625DF7639EC57B790E06713A555CA9E5
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_150ADF3B78070879338233DADB4D435F625DF7639EC57B790E06713A555CA9E5, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_150ADF3B78070879338233DADB4D435F625DF7639EC57B790E06713A555CA9E5, (void*)(&value));
		}
	}

	// Token: 0x170013AC RID: 5036
	// (get) Token: 0x060068DE RID: 26846 RVA: 0x0023718C File Offset: 0x0023538C
	// (set) Token: 0x060068DF RID: 26847 RVA: 0x002371AA File Offset: 0x002353AA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_5120 166ED64AD55DA1373758C8365D71D3115CFA2C21A6904B055D68F4E7CBE12122
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_5120 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_166ED64AD55DA1373758C8365D71D3115CFA2C21A6904B055D68F4E7CBE12122, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_166ED64AD55DA1373758C8365D71D3115CFA2C21A6904B055D68F4E7CBE12122, (void*)(&value));
		}
	}

	// Token: 0x170013AD RID: 5037
	// (get) Token: 0x060068E0 RID: 26848 RVA: 0x002371BC File Offset: 0x002353BC
	// (set) Token: 0x060068E1 RID: 26849 RVA: 0x002371DA File Offset: 0x002353DA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_128 19431BCEA58601E38F5D80999B735D529CA7EC294A8A3CC463E90E8BBBFB7199
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_128 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_19431BCEA58601E38F5D80999B735D529CA7EC294A8A3CC463E90E8BBBFB7199, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_19431BCEA58601E38F5D80999B735D529CA7EC294A8A3CC463E90E8BBBFB7199, (void*)(&value));
		}
	}

	// Token: 0x170013AE RID: 5038
	// (get) Token: 0x060068E2 RID: 26850 RVA: 0x002371EC File Offset: 0x002353EC
	// (set) Token: 0x060068E3 RID: 26851 RVA: 0x0023720A File Offset: 0x0023540A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_64 1A7C8DC3280280AAB4B04657941E2261F8BD452F79F430A07BD1B4C14BA58B93
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_64 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_1A7C8DC3280280AAB4B04657941E2261F8BD452F79F430A07BD1B4C14BA58B93, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_1A7C8DC3280280AAB4B04657941E2261F8BD452F79F430A07BD1B4C14BA58B93, (void*)(&value));
		}
	}

	// Token: 0x170013AF RID: 5039
	// (get) Token: 0x060068E4 RID: 26852 RVA: 0x0023721C File Offset: 0x0023541C
	// (set) Token: 0x060068E5 RID: 26853 RVA: 0x0023723A File Offset: 0x0023543A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_32 26F224CD5D9CB5AE36B8767E877A0035B4713194CC32311EA1697EEFF50C71AB
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_32 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_26F224CD5D9CB5AE36B8767E877A0035B4713194CC32311EA1697EEFF50C71AB, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_26F224CD5D9CB5AE36B8767E877A0035B4713194CC32311EA1697EEFF50C71AB, (void*)(&value));
		}
	}

	// Token: 0x170013B0 RID: 5040
	// (get) Token: 0x060068E6 RID: 26854 RVA: 0x0023724C File Offset: 0x0023544C
	// (set) Token: 0x060068E7 RID: 26855 RVA: 0x0023726A File Offset: 0x0023546A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_96 312BC4C7256E0CB735D462954C5B8110B7D71835B0827B68B9BA013556A4EC48
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_96 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_312BC4C7256E0CB735D462954C5B8110B7D71835B0827B68B9BA013556A4EC48, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_312BC4C7256E0CB735D462954C5B8110B7D71835B0827B68B9BA013556A4EC48, (void*)(&value));
		}
	}

	// Token: 0x170013B1 RID: 5041
	// (get) Token: 0x060068E8 RID: 26856 RVA: 0x0023727C File Offset: 0x0023547C
	// (set) Token: 0x060068E9 RID: 26857 RVA: 0x0023729A File Offset: 0x0023549A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_576 31B73E648689B9DD93B0B426840C27135F65D125AEEC68D7D078ADEB6304D324
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_576 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_31B73E648689B9DD93B0B426840C27135F65D125AEEC68D7D078ADEB6304D324, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_31B73E648689B9DD93B0B426840C27135F65D125AEEC68D7D078ADEB6304D324, (void*)(&value));
		}
	}

	// Token: 0x170013B2 RID: 5042
	// (get) Token: 0x060068EA RID: 26858 RVA: 0x002372AC File Offset: 0x002354AC
	// (set) Token: 0x060068EB RID: 26859 RVA: 0x002372CA File Offset: 0x002354CA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_96 3981A8B4D7B4688FAE246263B44512D1738F5ED4B868734FA3A4C30AECAF57B2
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_96 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3981A8B4D7B4688FAE246263B44512D1738F5ED4B868734FA3A4C30AECAF57B2, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3981A8B4D7B4688FAE246263B44512D1738F5ED4B868734FA3A4C30AECAF57B2, (void*)(&value));
		}
	}

	// Token: 0x170013B3 RID: 5043
	// (get) Token: 0x060068EC RID: 26860 RVA: 0x002372DC File Offset: 0x002354DC
	// (set) Token: 0x060068ED RID: 26861 RVA: 0x002372FA File Offset: 0x002354FA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 3A7A13EF620BA126582B20D7074231A0F4D14B6D170651EAD7A5CBA1F0B0F830
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3A7A13EF620BA126582B20D7074231A0F4D14B6D170651EAD7A5CBA1F0B0F830, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3A7A13EF620BA126582B20D7074231A0F4D14B6D170651EAD7A5CBA1F0B0F830, (void*)(&value));
		}
	}

	// Token: 0x170013B4 RID: 5044
	// (get) Token: 0x060068EE RID: 26862 RVA: 0x0023730C File Offset: 0x0023550C
	// (set) Token: 0x060068EF RID: 26863 RVA: 0x0023732A File Offset: 0x0023552A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 3A9A1D6A7993E8151BD0D9DC622D6263BCEA0B210AAC2AB0A432AB4639CC7C1F
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3A9A1D6A7993E8151BD0D9DC622D6263BCEA0B210AAC2AB0A432AB4639CC7C1F, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3A9A1D6A7993E8151BD0D9DC622D6263BCEA0B210AAC2AB0A432AB4639CC7C1F, (void*)(&value));
		}
	}

	// Token: 0x170013B5 RID: 5045
	// (get) Token: 0x060068F0 RID: 26864 RVA: 0x0023733C File Offset: 0x0023553C
	// (set) Token: 0x060068F1 RID: 26865 RVA: 0x0023735A File Offset: 0x0023555A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_136 3C0347798D1904436CB9E33DAE0124510AA7E18F4241391E1821A82136C2CFE3
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_136 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3C0347798D1904436CB9E33DAE0124510AA7E18F4241391E1821A82136C2CFE3, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_3C0347798D1904436CB9E33DAE0124510AA7E18F4241391E1821A82136C2CFE3, (void*)(&value));
		}
	}

	// Token: 0x170013B6 RID: 5046
	// (get) Token: 0x060068F2 RID: 26866 RVA: 0x0023736C File Offset: 0x0023556C
	// (set) Token: 0x060068F3 RID: 26867 RVA: 0x0023738A File Offset: 0x0023558A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_200 414690C1EDD43034229489AB29A3D8E2D41AE89F59F905D0BB52A3E125774EAA
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_200 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_414690C1EDD43034229489AB29A3D8E2D41AE89F59F905D0BB52A3E125774EAA, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_414690C1EDD43034229489AB29A3D8E2D41AE89F59F905D0BB52A3E125774EAA, (void*)(&value));
		}
	}

	// Token: 0x170013B7 RID: 5047
	// (get) Token: 0x060068F4 RID: 26868 RVA: 0x0023739C File Offset: 0x0023559C
	// (set) Token: 0x060068F5 RID: 26869 RVA: 0x002373BA File Offset: 0x002355BA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_36 4C7E2B6EF6530C5F9B191FEEAF9D0EE86308E7EC2C3691CA0F528B8A4BB26510
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_36 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_4C7E2B6EF6530C5F9B191FEEAF9D0EE86308E7EC2C3691CA0F528B8A4BB26510, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_4C7E2B6EF6530C5F9B191FEEAF9D0EE86308E7EC2C3691CA0F528B8A4BB26510, (void*)(&value));
		}
	}

	// Token: 0x170013B8 RID: 5048
	// (get) Token: 0x060068F6 RID: 26870 RVA: 0x002373CC File Offset: 0x002355CC
	// (set) Token: 0x060068F7 RID: 26871 RVA: 0x002373EA File Offset: 0x002355EA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_24 4C93A4EC918799ABD0D49D7E8714457A9B2BB2F35301005CFC5CB09B71EB89A0
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_24 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_4C93A4EC918799ABD0D49D7E8714457A9B2BB2F35301005CFC5CB09B71EB89A0, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_4C93A4EC918799ABD0D49D7E8714457A9B2BB2F35301005CFC5CB09B71EB89A0, (void*)(&value));
		}
	}

	// Token: 0x170013B9 RID: 5049
	// (get) Token: 0x060068F8 RID: 26872 RVA: 0x002373FC File Offset: 0x002355FC
	// (set) Token: 0x060068F9 RID: 26873 RVA: 0x0023741A File Offset: 0x0023561A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 602AF44A79E8DD2C3448620CE9F754724B6EBE4225F1203C70B118BDCE9985DC
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_602AF44A79E8DD2C3448620CE9F754724B6EBE4225F1203C70B118BDCE9985DC, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_602AF44A79E8DD2C3448620CE9F754724B6EBE4225F1203C70B118BDCE9985DC, (void*)(&value));
		}
	}

	// Token: 0x170013BA RID: 5050
	// (get) Token: 0x060068FA RID: 26874 RVA: 0x0023742C File Offset: 0x0023562C
	// (set) Token: 0x060068FB RID: 26875 RVA: 0x0023744A File Offset: 0x0023564A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_864 60B965BB65E9656B7C430E76BFD1B84A57AA38A0D55D973D942479D398FA4B61
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_864 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_60B965BB65E9656B7C430E76BFD1B84A57AA38A0D55D973D942479D398FA4B61, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_60B965BB65E9656B7C430E76BFD1B84A57AA38A0D55D973D942479D398FA4B61, (void*)(&value));
		}
	}

	// Token: 0x170013BB RID: 5051
	// (get) Token: 0x060068FC RID: 26876 RVA: 0x0023745C File Offset: 0x0023565C
	// (set) Token: 0x060068FD RID: 26877 RVA: 0x0023747A File Offset: 0x0023567A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 675EF3EA363019FA0E2B3E855584AC17B0EF9E1CF3DCACFE9CBDD850B33964EF
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_675EF3EA363019FA0E2B3E855584AC17B0EF9E1CF3DCACFE9CBDD850B33964EF, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_675EF3EA363019FA0E2B3E855584AC17B0EF9E1CF3DCACFE9CBDD850B33964EF, (void*)(&value));
		}
	}

	// Token: 0x170013BC RID: 5052
	// (get) Token: 0x060068FE RID: 26878 RVA: 0x0023748C File Offset: 0x0023568C
	// (set) Token: 0x060068FF RID: 26879 RVA: 0x002374AA File Offset: 0x002356AA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_104 6A0A9FD7AB248EF63E6C21240139B494356A3E07D90B482CE9FB09F141CCB579
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_104 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6A0A9FD7AB248EF63E6C21240139B494356A3E07D90B482CE9FB09F141CCB579, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6A0A9FD7AB248EF63E6C21240139B494356A3E07D90B482CE9FB09F141CCB579, (void*)(&value));
		}
	}

	// Token: 0x170013BD RID: 5053
	// (get) Token: 0x06006900 RID: 26880 RVA: 0x002374BC File Offset: 0x002356BC
	// (set) Token: 0x06006901 RID: 26881 RVA: 0x002374DA File Offset: 0x002356DA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_40 6F843C62E32429EB7FD833D30D454CA8EBD7BE4540D13DC270704D6426DB7EEB
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_40 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6F843C62E32429EB7FD833D30D454CA8EBD7BE4540D13DC270704D6426DB7EEB, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_6F843C62E32429EB7FD833D30D454CA8EBD7BE4540D13DC270704D6426DB7EEB, (void*)(&value));
		}
	}

	// Token: 0x170013BE RID: 5054
	// (get) Token: 0x06006902 RID: 26882 RVA: 0x002374EC File Offset: 0x002356EC
	// (set) Token: 0x06006903 RID: 26883 RVA: 0x0023750A File Offset: 0x0023570A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_4480 74B0FE229390D9CCB2FB31CA5E2117E1C1CC74BBA9CB5E9C81EBEEF5DBA28B6C
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_4480 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_74B0FE229390D9CCB2FB31CA5E2117E1C1CC74BBA9CB5E9C81EBEEF5DBA28B6C, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_74B0FE229390D9CCB2FB31CA5E2117E1C1CC74BBA9CB5E9C81EBEEF5DBA28B6C, (void*)(&value));
		}
	}

	// Token: 0x170013BF RID: 5055
	// (get) Token: 0x06006904 RID: 26884 RVA: 0x0023751C File Offset: 0x0023571C
	// (set) Token: 0x06006905 RID: 26885 RVA: 0x0023753A File Offset: 0x0023573A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_24 753D5E1ADA77B20B9959A1030B8E0BA5CF925F2881D3635C3F791E5A0AE0EEB1
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_24 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_753D5E1ADA77B20B9959A1030B8E0BA5CF925F2881D3635C3F791E5A0AE0EEB1, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_753D5E1ADA77B20B9959A1030B8E0BA5CF925F2881D3635C3F791E5A0AE0EEB1, (void*)(&value));
		}
	}

	// Token: 0x170013C0 RID: 5056
	// (get) Token: 0x06006906 RID: 26886 RVA: 0x0023754C File Offset: 0x0023574C
	// (set) Token: 0x06006907 RID: 26887 RVA: 0x0023756A File Offset: 0x0023576A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_96 7815BB712A6D8F7E2BFE959EC3578A069089E0C5B5A63CCDFAA953980B215B3E
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_96 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_7815BB712A6D8F7E2BFE959EC3578A069089E0C5B5A63CCDFAA953980B215B3E, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_7815BB712A6D8F7E2BFE959EC3578A069089E0C5B5A63CCDFAA953980B215B3E, (void*)(&value));
		}
	}

	// Token: 0x170013C1 RID: 5057
	// (get) Token: 0x06006908 RID: 26888 RVA: 0x0023757C File Offset: 0x0023577C
	// (set) Token: 0x06006909 RID: 26889 RVA: 0x0023759A File Offset: 0x0023579A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 80D1A9998DAD9BF080150E1938A1FA5C4CAB1B011207A41B269C7DB148CFF21B
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_80D1A9998DAD9BF080150E1938A1FA5C4CAB1B011207A41B269C7DB148CFF21B, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_80D1A9998DAD9BF080150E1938A1FA5C4CAB1B011207A41B269C7DB148CFF21B, (void*)(&value));
		}
	}

	// Token: 0x170013C2 RID: 5058
	// (get) Token: 0x0600690A RID: 26890 RVA: 0x002375AC File Offset: 0x002357AC
	// (set) Token: 0x0600690B RID: 26891 RVA: 0x002375CA File Offset: 0x002357CA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_24 8AFB64359493F2F6F2E53A7779F7E2E0A0C5B082F0169E3F1A82CE55E51B605F
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_24 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_8AFB64359493F2F6F2E53A7779F7E2E0A0C5B082F0169E3F1A82CE55E51B605F, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_8AFB64359493F2F6F2E53A7779F7E2E0A0C5B082F0169E3F1A82CE55E51B605F, (void*)(&value));
		}
	}

	// Token: 0x170013C3 RID: 5059
	// (get) Token: 0x0600690C RID: 26892 RVA: 0x002375DC File Offset: 0x002357DC
	// (set) Token: 0x0600690D RID: 26893 RVA: 0x002375FA File Offset: 0x002357FA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_2048 903088B3ED84F3BC399E07866758BC1B0D48B07E259D87A04F62053B060DA9CD
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_2048 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_903088B3ED84F3BC399E07866758BC1B0D48B07E259D87A04F62053B060DA9CD, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_903088B3ED84F3BC399E07866758BC1B0D48B07E259D87A04F62053B060DA9CD, (void*)(&value));
		}
	}

	// Token: 0x170013C4 RID: 5060
	// (get) Token: 0x0600690E RID: 26894 RVA: 0x0023760C File Offset: 0x0023580C
	// (set) Token: 0x0600690F RID: 26895 RVA: 0x0023762A File Offset: 0x0023582A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_100 94B32A0DD54D0AA9D39E3C1A06690550136C23DA388E8F92B1FB04644A854E0C
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_100 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_94B32A0DD54D0AA9D39E3C1A06690550136C23DA388E8F92B1FB04644A854E0C, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_94B32A0DD54D0AA9D39E3C1A06690550136C23DA388E8F92B1FB04644A854E0C, (void*)(&value));
		}
	}

	// Token: 0x170013C5 RID: 5061
	// (get) Token: 0x06006910 RID: 26896 RVA: 0x0023763C File Offset: 0x0023583C
	// (set) Token: 0x06006911 RID: 26897 RVA: 0x0023765A File Offset: 0x0023585A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_32 95853D8881732E63777CF081EF757E3A1D025544145D488F88F1A2C2A6FCA008
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_32 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_95853D8881732E63777CF081EF757E3A1D025544145D488F88F1A2C2A6FCA008, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_95853D8881732E63777CF081EF757E3A1D025544145D488F88F1A2C2A6FCA008, (void*)(&value));
		}
	}

	// Token: 0x170013C6 RID: 5062
	// (get) Token: 0x06006912 RID: 26898 RVA: 0x0023766C File Offset: 0x0023586C
	// (set) Token: 0x06006913 RID: 26899 RVA: 0x0023768A File Offset: 0x0023588A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_28 9DB5F4A802E647884CB6AC842AA921531152C1EA28461A695F49291A6B66943F
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_28 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_9DB5F4A802E647884CB6AC842AA921531152C1EA28461A695F49291A6B66943F, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_9DB5F4A802E647884CB6AC842AA921531152C1EA28461A695F49291A6B66943F, (void*)(&value));
		}
	}

	// Token: 0x170013C7 RID: 5063
	// (get) Token: 0x06006914 RID: 26900 RVA: 0x0023769C File Offset: 0x0023589C
	// (set) Token: 0x06006915 RID: 26901 RVA: 0x002376BA File Offset: 0x002358BA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_100 A0F2B0EA91FC933B70E6B34E8A86F82FFB029DE52E4E48B264F08511F3196BEF
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_100 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_A0F2B0EA91FC933B70E6B34E8A86F82FFB029DE52E4E48B264F08511F3196BEF, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_A0F2B0EA91FC933B70E6B34E8A86F82FFB029DE52E4E48B264F08511F3196BEF, (void*)(&value));
		}
	}

	// Token: 0x170013C8 RID: 5064
	// (get) Token: 0x06006916 RID: 26902 RVA: 0x002376CC File Offset: 0x002358CC
	// (set) Token: 0x06006917 RID: 26903 RVA: 0x002376EA File Offset: 0x002358EA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 A88D999B2051A2E045CBAF94AAE2782E68B66E50FC685F462C43483120A4CEB4
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_A88D999B2051A2E045CBAF94AAE2782E68B66E50FC685F462C43483120A4CEB4, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_A88D999B2051A2E045CBAF94AAE2782E68B66E50FC685F462C43483120A4CEB4, (void*)(&value));
		}
	}

	// Token: 0x170013C9 RID: 5065
	// (get) Token: 0x06006918 RID: 26904 RVA: 0x002376FC File Offset: 0x002358FC
	// (set) Token: 0x06006919 RID: 26905 RVA: 0x0023771A File Offset: 0x0023591A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 B8D8906AC56D792E6C9D398058B0693893A5E30FF78102DEE912F521FF78B132
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B8D8906AC56D792E6C9D398058B0693893A5E30FF78102DEE912F521FF78B132, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B8D8906AC56D792E6C9D398058B0693893A5E30FF78102DEE912F521FF78B132, (void*)(&value));
		}
	}

	// Token: 0x170013CA RID: 5066
	// (get) Token: 0x0600691A RID: 26906 RVA: 0x0023772C File Offset: 0x0023592C
	// (set) Token: 0x0600691B RID: 26907 RVA: 0x0023774A File Offset: 0x0023594A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_36 B94D26CC74B3661C2F35A8D65F830F186E288414B1D13F5C0D78A6F6FDF0D88C
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_36 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B94D26CC74B3661C2F35A8D65F830F186E288414B1D13F5C0D78A6F6FDF0D88C, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_B94D26CC74B3661C2F35A8D65F830F186E288414B1D13F5C0D78A6F6FDF0D88C, (void*)(&value));
		}
	}

	// Token: 0x170013CB RID: 5067
	// (get) Token: 0x0600691C RID: 26908 RVA: 0x0023775C File Offset: 0x0023595C
	// (set) Token: 0x0600691D RID: 26909 RVA: 0x0023777A File Offset: 0x0023597A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_144 BDFF4BF48DBC7214A392CF884F7F2A6073CCDB77CA3EB11BEBB93DA8ED8B2158
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_144 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_BDFF4BF48DBC7214A392CF884F7F2A6073CCDB77CA3EB11BEBB93DA8ED8B2158, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_BDFF4BF48DBC7214A392CF884F7F2A6073CCDB77CA3EB11BEBB93DA8ED8B2158, (void*)(&value));
		}
	}

	// Token: 0x170013CC RID: 5068
	// (get) Token: 0x0600691E RID: 26910 RVA: 0x0023778C File Offset: 0x0023598C
	// (set) Token: 0x0600691F RID: 26911 RVA: 0x002377AA File Offset: 0x002359AA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_48 C592C1F7EFCEE1A6044B88979FB26CC22D22E5B12039579EE5EF1765EFF6C580
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_48 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_C592C1F7EFCEE1A6044B88979FB26CC22D22E5B12039579EE5EF1765EFF6C580, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_C592C1F7EFCEE1A6044B88979FB26CC22D22E5B12039579EE5EF1765EFF6C580, (void*)(&value));
		}
	}

	// Token: 0x170013CD RID: 5069
	// (get) Token: 0x06006920 RID: 26912 RVA: 0x002377BC File Offset: 0x002359BC
	// (set) Token: 0x06006921 RID: 26913 RVA: 0x002377DA File Offset: 0x002359DA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_576 CAE6939691EE17FA45FEAE4A731F612ED2C6DCC7CD35D1F0BE9E486FD960C9C9
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_576 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_CAE6939691EE17FA45FEAE4A731F612ED2C6DCC7CD35D1F0BE9E486FD960C9C9, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_CAE6939691EE17FA45FEAE4A731F612ED2C6DCC7CD35D1F0BE9E486FD960C9C9, (void*)(&value));
		}
	}

	// Token: 0x170013CE RID: 5070
	// (get) Token: 0x06006922 RID: 26914 RVA: 0x002377EC File Offset: 0x002359EC
	// (set) Token: 0x06006923 RID: 26915 RVA: 0x0023780A File Offset: 0x00235A0A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_64 D10E3D59BD6AD5CB4BCB53B1A015C024866004634D836A94ABBBD127B2D2BF34
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_64 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_D10E3D59BD6AD5CB4BCB53B1A015C024866004634D836A94ABBBD127B2D2BF34, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_D10E3D59BD6AD5CB4BCB53B1A015C024866004634D836A94ABBBD127B2D2BF34, (void*)(&value));
		}
	}

	// Token: 0x170013CF RID: 5071
	// (get) Token: 0x06006924 RID: 26916 RVA: 0x0023781C File Offset: 0x00235A1C
	// (set) Token: 0x06006925 RID: 26917 RVA: 0x0023783A File Offset: 0x00235A3A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_200 DFF88A40C6B25DC78B9940DEE88C8ACE92C192949231288E657194DE5C41591C
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_200 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_DFF88A40C6B25DC78B9940DEE88C8ACE92C192949231288E657194DE5C41591C, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_DFF88A40C6B25DC78B9940DEE88C8ACE92C192949231288E657194DE5C41591C, (void*)(&value));
		}
	}

	// Token: 0x170013D0 RID: 5072
	// (get) Token: 0x06006926 RID: 26918 RVA: 0x0023784C File Offset: 0x00235A4C
	// (set) Token: 0x06006927 RID: 26919 RVA: 0x0023786A File Offset: 0x00235A6A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_48 E0391ABAD1B2DD86133B863EAEAB420CE76146C55F93B98CFE2E3E212278B22E
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_48 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_E0391ABAD1B2DD86133B863EAEAB420CE76146C55F93B98CFE2E3E212278B22E, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_E0391ABAD1B2DD86133B863EAEAB420CE76146C55F93B98CFE2E3E212278B22E, (void*)(&value));
		}
	}

	// Token: 0x170013D1 RID: 5073
	// (get) Token: 0x06006928 RID: 26920 RVA: 0x0023787C File Offset: 0x00235A7C
	// (set) Token: 0x06006929 RID: 26921 RVA: 0x0023789A File Offset: 0x00235A9A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 F332C2A131A049FDC58629EC1C327578586C6CD7D2958B0983EA9CAE43470AF8
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F332C2A131A049FDC58629EC1C327578586C6CD7D2958B0983EA9CAE43470AF8, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F332C2A131A049FDC58629EC1C327578586C6CD7D2958B0983EA9CAE43470AF8, (void*)(&value));
		}
	}

	// Token: 0x170013D2 RID: 5074
	// (get) Token: 0x0600692A RID: 26922 RVA: 0x002378AC File Offset: 0x00235AAC
	// (set) Token: 0x0600692B RID: 26923 RVA: 0x002378CA File Offset: 0x00235ACA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 F4D153737E81DDCFE5434FFEA76A58C5E9C789804D56FA67874BF2D3687B2BB1
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F4D153737E81DDCFE5434FFEA76A58C5E9C789804D56FA67874BF2D3687B2BB1, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F4D153737E81DDCFE5434FFEA76A58C5E9C789804D56FA67874BF2D3687B2BB1, (void*)(&value));
		}
	}

	// Token: 0x170013D3 RID: 5075
	// (get) Token: 0x0600692C RID: 26924 RVA: 0x002378DC File Offset: 0x00235ADC
	// (set) Token: 0x0600692D RID: 26925 RVA: 0x002378FA File Offset: 0x00235AFA
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_32 F647826F7856AD0FC80E9AE54EA3D7C2EE375FAB1C45053A4B325E4751EFEBD3
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_32 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F647826F7856AD0FC80E9AE54EA3D7C2EE375FAB1C45053A4B325E4751EFEBD3, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F647826F7856AD0FC80E9AE54EA3D7C2EE375FAB1C45053A4B325E4751EFEBD3, (void*)(&value));
		}
	}

	// Token: 0x170013D4 RID: 5076
	// (get) Token: 0x0600692E RID: 26926 RVA: 0x0023790C File Offset: 0x00235B0C
	// (set) Token: 0x0600692F RID: 26927 RVA: 0x0023792A File Offset: 0x00235B2A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_14 F69AE5FA1B0683C4BF3EFAA06507D1A30F94E8AE3F1E87D87982A7BF7AF2CA9D
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_14 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F69AE5FA1B0683C4BF3EFAA06507D1A30F94E8AE3F1E87D87982A7BF7AF2CA9D, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F69AE5FA1B0683C4BF3EFAA06507D1A30F94E8AE3F1E87D87982A7BF7AF2CA9D, (void*)(&value));
		}
	}

	// Token: 0x170013D5 RID: 5077
	// (get) Token: 0x06006930 RID: 26928 RVA: 0x0023793C File Offset: 0x00235B3C
	// (set) Token: 0x06006931 RID: 26929 RVA: 0x0023795A File Offset: 0x00235B5A
	public unsafe static global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 F6BB1294DA2F78CD935B01C7656280DF5EAA0439E9D97BC03775825A41A508E4
	{
		get
		{
			global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16 _StaticArrayInitTypeSize_;
			IL2CPP.il2cpp_field_static_get_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F6BB1294DA2F78CD935B01C7656280DF5EAA0439E9D97BC03775825A41A508E4, (void*)(&_StaticArrayInitTypeSize_));
			return _StaticArrayInitTypeSize_;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(global::_PrivateImplementationDetails_.NativeFieldInfoPtr_F6BB1294DA2F78CD935B01C7656280DF5EAA0439E9D97BC03775825A41A508E4, (void*)(&value));
		}
	}

	// Token: 0x04005646 RID: 22086
	private static readonly IntPtr NativeFieldInfoPtr_01A65B0322575E87F278C17BD95767BAFA17201D1FF0A970797A4BC051991187;

	// Token: 0x04005647 RID: 22087
	private static readonly IntPtr NativeFieldInfoPtr_0EBEEB28BBEE78B9A12CCA508C2FFB4ADFFDE0983AEC60457A6F4B2ACCB94757;

	// Token: 0x04005648 RID: 22088
	private static readonly IntPtr NativeFieldInfoPtr_1067EC685302D92956C9A2A3DFCBF7576F0A3013D0E84F611E64165DAC1F92A2;

	// Token: 0x04005649 RID: 22089
	private static readonly IntPtr NativeFieldInfoPtr_11242917A6908DA9B02894BEEFE9BD6C1EA9AB9F4E10DC72D3FDAA9785DCFAB7;

	// Token: 0x0400564A RID: 22090
	private static readonly IntPtr NativeFieldInfoPtr_14CA8D59DF30A74B63ABD78F5747B35D72B97C9592AB91A3CE5C9F3E694E74E5;

	// Token: 0x0400564B RID: 22091
	private static readonly IntPtr NativeFieldInfoPtr_150ADF3B78070879338233DADB4D435F625DF7639EC57B790E06713A555CA9E5;

	// Token: 0x0400564C RID: 22092
	private static readonly IntPtr NativeFieldInfoPtr_166ED64AD55DA1373758C8365D71D3115CFA2C21A6904B055D68F4E7CBE12122;

	// Token: 0x0400564D RID: 22093
	private static readonly IntPtr NativeFieldInfoPtr_19431BCEA58601E38F5D80999B735D529CA7EC294A8A3CC463E90E8BBBFB7199;

	// Token: 0x0400564E RID: 22094
	private static readonly IntPtr NativeFieldInfoPtr_1A7C8DC3280280AAB4B04657941E2261F8BD452F79F430A07BD1B4C14BA58B93;

	// Token: 0x0400564F RID: 22095
	private static readonly IntPtr NativeFieldInfoPtr_26F224CD5D9CB5AE36B8767E877A0035B4713194CC32311EA1697EEFF50C71AB;

	// Token: 0x04005650 RID: 22096
	private static readonly IntPtr NativeFieldInfoPtr_312BC4C7256E0CB735D462954C5B8110B7D71835B0827B68B9BA013556A4EC48;

	// Token: 0x04005651 RID: 22097
	private static readonly IntPtr NativeFieldInfoPtr_31B73E648689B9DD93B0B426840C27135F65D125AEEC68D7D078ADEB6304D324;

	// Token: 0x04005652 RID: 22098
	private static readonly IntPtr NativeFieldInfoPtr_3981A8B4D7B4688FAE246263B44512D1738F5ED4B868734FA3A4C30AECAF57B2;

	// Token: 0x04005653 RID: 22099
	private static readonly IntPtr NativeFieldInfoPtr_3A7A13EF620BA126582B20D7074231A0F4D14B6D170651EAD7A5CBA1F0B0F830;

	// Token: 0x04005654 RID: 22100
	private static readonly IntPtr NativeFieldInfoPtr_3A9A1D6A7993E8151BD0D9DC622D6263BCEA0B210AAC2AB0A432AB4639CC7C1F;

	// Token: 0x04005655 RID: 22101
	private static readonly IntPtr NativeFieldInfoPtr_3C0347798D1904436CB9E33DAE0124510AA7E18F4241391E1821A82136C2CFE3;

	// Token: 0x04005656 RID: 22102
	private static readonly IntPtr NativeFieldInfoPtr_414690C1EDD43034229489AB29A3D8E2D41AE89F59F905D0BB52A3E125774EAA;

	// Token: 0x04005657 RID: 22103
	private static readonly IntPtr NativeFieldInfoPtr_4C7E2B6EF6530C5F9B191FEEAF9D0EE86308E7EC2C3691CA0F528B8A4BB26510;

	// Token: 0x04005658 RID: 22104
	private static readonly IntPtr NativeFieldInfoPtr_4C93A4EC918799ABD0D49D7E8714457A9B2BB2F35301005CFC5CB09B71EB89A0;

	// Token: 0x04005659 RID: 22105
	private static readonly IntPtr NativeFieldInfoPtr_602AF44A79E8DD2C3448620CE9F754724B6EBE4225F1203C70B118BDCE9985DC;

	// Token: 0x0400565A RID: 22106
	private static readonly IntPtr NativeFieldInfoPtr_60B965BB65E9656B7C430E76BFD1B84A57AA38A0D55D973D942479D398FA4B61;

	// Token: 0x0400565B RID: 22107
	private static readonly IntPtr NativeFieldInfoPtr_675EF3EA363019FA0E2B3E855584AC17B0EF9E1CF3DCACFE9CBDD850B33964EF;

	// Token: 0x0400565C RID: 22108
	private static readonly IntPtr NativeFieldInfoPtr_6A0A9FD7AB248EF63E6C21240139B494356A3E07D90B482CE9FB09F141CCB579;

	// Token: 0x0400565D RID: 22109
	private static readonly IntPtr NativeFieldInfoPtr_6F843C62E32429EB7FD833D30D454CA8EBD7BE4540D13DC270704D6426DB7EEB;

	// Token: 0x0400565E RID: 22110
	private static readonly IntPtr NativeFieldInfoPtr_74B0FE229390D9CCB2FB31CA5E2117E1C1CC74BBA9CB5E9C81EBEEF5DBA28B6C;

	// Token: 0x0400565F RID: 22111
	private static readonly IntPtr NativeFieldInfoPtr_753D5E1ADA77B20B9959A1030B8E0BA5CF925F2881D3635C3F791E5A0AE0EEB1;

	// Token: 0x04005660 RID: 22112
	private static readonly IntPtr NativeFieldInfoPtr_7815BB712A6D8F7E2BFE959EC3578A069089E0C5B5A63CCDFAA953980B215B3E;

	// Token: 0x04005661 RID: 22113
	private static readonly IntPtr NativeFieldInfoPtr_80D1A9998DAD9BF080150E1938A1FA5C4CAB1B011207A41B269C7DB148CFF21B;

	// Token: 0x04005662 RID: 22114
	private static readonly IntPtr NativeFieldInfoPtr_8AFB64359493F2F6F2E53A7779F7E2E0A0C5B082F0169E3F1A82CE55E51B605F;

	// Token: 0x04005663 RID: 22115
	private static readonly IntPtr NativeFieldInfoPtr_903088B3ED84F3BC399E07866758BC1B0D48B07E259D87A04F62053B060DA9CD;

	// Token: 0x04005664 RID: 22116
	private static readonly IntPtr NativeFieldInfoPtr_94B32A0DD54D0AA9D39E3C1A06690550136C23DA388E8F92B1FB04644A854E0C;

	// Token: 0x04005665 RID: 22117
	private static readonly IntPtr NativeFieldInfoPtr_95853D8881732E63777CF081EF757E3A1D025544145D488F88F1A2C2A6FCA008;

	// Token: 0x04005666 RID: 22118
	private static readonly IntPtr NativeFieldInfoPtr_9DB5F4A802E647884CB6AC842AA921531152C1EA28461A695F49291A6B66943F;

	// Token: 0x04005667 RID: 22119
	private static readonly IntPtr NativeFieldInfoPtr_A0F2B0EA91FC933B70E6B34E8A86F82FFB029DE52E4E48B264F08511F3196BEF;

	// Token: 0x04005668 RID: 22120
	private static readonly IntPtr NativeFieldInfoPtr_A88D999B2051A2E045CBAF94AAE2782E68B66E50FC685F462C43483120A4CEB4;

	// Token: 0x04005669 RID: 22121
	private static readonly IntPtr NativeFieldInfoPtr_B8D8906AC56D792E6C9D398058B0693893A5E30FF78102DEE912F521FF78B132;

	// Token: 0x0400566A RID: 22122
	private static readonly IntPtr NativeFieldInfoPtr_B94D26CC74B3661C2F35A8D65F830F186E288414B1D13F5C0D78A6F6FDF0D88C;

	// Token: 0x0400566B RID: 22123
	private static readonly IntPtr NativeFieldInfoPtr_BDFF4BF48DBC7214A392CF884F7F2A6073CCDB77CA3EB11BEBB93DA8ED8B2158;

	// Token: 0x0400566C RID: 22124
	private static readonly IntPtr NativeFieldInfoPtr_C592C1F7EFCEE1A6044B88979FB26CC22D22E5B12039579EE5EF1765EFF6C580;

	// Token: 0x0400566D RID: 22125
	private static readonly IntPtr NativeFieldInfoPtr_CAE6939691EE17FA45FEAE4A731F612ED2C6DCC7CD35D1F0BE9E486FD960C9C9;

	// Token: 0x0400566E RID: 22126
	private static readonly IntPtr NativeFieldInfoPtr_D10E3D59BD6AD5CB4BCB53B1A015C024866004634D836A94ABBBD127B2D2BF34;

	// Token: 0x0400566F RID: 22127
	private static readonly IntPtr NativeFieldInfoPtr_DFF88A40C6B25DC78B9940DEE88C8ACE92C192949231288E657194DE5C41591C;

	// Token: 0x04005670 RID: 22128
	private static readonly IntPtr NativeFieldInfoPtr_E0391ABAD1B2DD86133B863EAEAB420CE76146C55F93B98CFE2E3E212278B22E;

	// Token: 0x04005671 RID: 22129
	private static readonly IntPtr NativeFieldInfoPtr_F332C2A131A049FDC58629EC1C327578586C6CD7D2958B0983EA9CAE43470AF8;

	// Token: 0x04005672 RID: 22130
	private static readonly IntPtr NativeFieldInfoPtr_F4D153737E81DDCFE5434FFEA76A58C5E9C789804D56FA67874BF2D3687B2BB1;

	// Token: 0x04005673 RID: 22131
	private static readonly IntPtr NativeFieldInfoPtr_F647826F7856AD0FC80E9AE54EA3D7C2EE375FAB1C45053A4B325E4751EFEBD3;

	// Token: 0x04005674 RID: 22132
	private static readonly IntPtr NativeFieldInfoPtr_F69AE5FA1B0683C4BF3EFAA06507D1A30F94E8AE3F1E87D87982A7BF7AF2CA9D;

	// Token: 0x04005675 RID: 22133
	private static readonly IntPtr NativeFieldInfoPtr_F6BB1294DA2F78CD935B01C7656280DF5EAA0439E9D97BC03775825A41A508E4;

	// Token: 0x04005676 RID: 22134
	private static readonly IntPtr NativeMethodInfoPtr_ComputeStringHash_Internal_Static_UInt32_String_0;

	// Token: 0x02000243 RID: 579
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=14")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_14
	{
		// Token: 0x06006932 RID: 26930 RVA: 0x0023796A File Offset: 0x00235B6A
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_14()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_14>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=14");
		}

		// Token: 0x06006933 RID: 26931 RVA: 0x00237980 File Offset: 0x00235B80
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_14>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000244 RID: 580
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=16")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_16
	{
		// Token: 0x06006934 RID: 26932 RVA: 0x00237992 File Offset: 0x00235B92
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_16()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=16");
		}

		// Token: 0x06006935 RID: 26933 RVA: 0x002379A8 File Offset: 0x00235BA8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_16>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000245 RID: 581
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=24")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_24
	{
		// Token: 0x06006936 RID: 26934 RVA: 0x002379BA File Offset: 0x00235BBA
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_24()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_24>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=24");
		}

		// Token: 0x06006937 RID: 26935 RVA: 0x002379D0 File Offset: 0x00235BD0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_24>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000246 RID: 582
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=28")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_28
	{
		// Token: 0x06006938 RID: 26936 RVA: 0x002379E2 File Offset: 0x00235BE2
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_28()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_28>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=28");
		}

		// Token: 0x06006939 RID: 26937 RVA: 0x002379F8 File Offset: 0x00235BF8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_28>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000247 RID: 583
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=32")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_32
	{
		// Token: 0x0600693A RID: 26938 RVA: 0x00237A0A File Offset: 0x00235C0A
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_32()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=32");
		}

		// Token: 0x0600693B RID: 26939 RVA: 0x00237A20 File Offset: 0x00235C20
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_32>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000248 RID: 584
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=36")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_36
	{
		// Token: 0x0600693C RID: 26940 RVA: 0x00237A32 File Offset: 0x00235C32
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_36()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_36>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=36");
		}

		// Token: 0x0600693D RID: 26941 RVA: 0x00237A48 File Offset: 0x00235C48
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_36>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000249 RID: 585
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=40")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_40
	{
		// Token: 0x0600693E RID: 26942 RVA: 0x00237A5A File Offset: 0x00235C5A
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_40()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_40>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=40");
		}

		// Token: 0x0600693F RID: 26943 RVA: 0x00237A70 File Offset: 0x00235C70
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_40>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x0200024A RID: 586
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=48")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_48
	{
		// Token: 0x06006940 RID: 26944 RVA: 0x00237A82 File Offset: 0x00235C82
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_48()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_48>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=48");
		}

		// Token: 0x06006941 RID: 26945 RVA: 0x00237A98 File Offset: 0x00235C98
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_48>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x0200024B RID: 587
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=64")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_64
	{
		// Token: 0x06006942 RID: 26946 RVA: 0x00237AAA File Offset: 0x00235CAA
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_64()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=64");
		}

		// Token: 0x06006943 RID: 26947 RVA: 0x00237AC0 File Offset: 0x00235CC0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_64>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x0200024C RID: 588
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=96")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_96
	{
		// Token: 0x06006944 RID: 26948 RVA: 0x00237AD2 File Offset: 0x00235CD2
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_96()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_96>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=96");
		}

		// Token: 0x06006945 RID: 26949 RVA: 0x00237AE8 File Offset: 0x00235CE8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_96>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x0200024D RID: 589
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=100")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_100
	{
		// Token: 0x06006946 RID: 26950 RVA: 0x00237AFA File Offset: 0x00235CFA
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_100()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_100>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=100");
		}

		// Token: 0x06006947 RID: 26951 RVA: 0x00237B10 File Offset: 0x00235D10
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_100>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x0200024E RID: 590
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=104")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_104
	{
		// Token: 0x06006948 RID: 26952 RVA: 0x00237B22 File Offset: 0x00235D22
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_104()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_104>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=104");
		}

		// Token: 0x06006949 RID: 26953 RVA: 0x00237B38 File Offset: 0x00235D38
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_104>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x0200024F RID: 591
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=128")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_128
	{
		// Token: 0x0600694A RID: 26954 RVA: 0x00237B4A File Offset: 0x00235D4A
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_128()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_128>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=128");
		}

		// Token: 0x0600694B RID: 26955 RVA: 0x00237B60 File Offset: 0x00235D60
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_128>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000250 RID: 592
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=136")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_136
	{
		// Token: 0x0600694C RID: 26956 RVA: 0x00237B72 File Offset: 0x00235D72
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_136()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_136>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=136");
		}

		// Token: 0x0600694D RID: 26957 RVA: 0x00237B88 File Offset: 0x00235D88
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_136>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000251 RID: 593
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=144")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_144
	{
		// Token: 0x0600694E RID: 26958 RVA: 0x00237B9A File Offset: 0x00235D9A
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_144()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_144>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=144");
		}

		// Token: 0x0600694F RID: 26959 RVA: 0x00237BB0 File Offset: 0x00235DB0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_144>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000252 RID: 594
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=200")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_200
	{
		// Token: 0x06006950 RID: 26960 RVA: 0x00237BC2 File Offset: 0x00235DC2
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_200()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_200>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=200");
		}

		// Token: 0x06006951 RID: 26961 RVA: 0x00237BD8 File Offset: 0x00235DD8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_200>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000253 RID: 595
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=576")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_576
	{
		// Token: 0x06006952 RID: 26962 RVA: 0x00237BEA File Offset: 0x00235DEA
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_576()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_576>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=576");
		}

		// Token: 0x06006953 RID: 26963 RVA: 0x00237C00 File Offset: 0x00235E00
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_576>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000254 RID: 596
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=864")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_864
	{
		// Token: 0x06006954 RID: 26964 RVA: 0x00237C12 File Offset: 0x00235E12
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_864()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_864>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=864");
		}

		// Token: 0x06006955 RID: 26965 RVA: 0x00237C28 File Offset: 0x00235E28
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_864>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000255 RID: 597
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=2048")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_2048
	{
		// Token: 0x06006956 RID: 26966 RVA: 0x00237C3A File Offset: 0x00235E3A
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_2048()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_2048>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=2048");
		}

		// Token: 0x06006957 RID: 26967 RVA: 0x00237C50 File Offset: 0x00235E50
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_2048>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000256 RID: 598
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=4480")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_4480
	{
		// Token: 0x06006958 RID: 26968 RVA: 0x00237C62 File Offset: 0x00235E62
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_4480()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_4480>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=4480");
		}

		// Token: 0x06006959 RID: 26969 RVA: 0x00237C78 File Offset: 0x00235E78
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_4480>.NativeClassPtr, ref this));
		}
	}

	// Token: 0x02000257 RID: 599
	[ObfuscatedName("<PrivateImplementationDetails>/__StaticArrayInitTypeSize=5120")]
	[StructLayout(2)]
	public struct __StaticArrayInitTypeSize_5120
	{
		// Token: 0x0600695A RID: 26970 RVA: 0x00237C8A File Offset: 0x00235E8A
		// Note: this type is marked as 'beforefieldinit'.
		static __StaticArrayInitTypeSize_5120()
		{
			Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_5120>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<global::_PrivateImplementationDetails_>.NativeClassPtr, "__StaticArrayInitTypeSize=5120");
		}

		// Token: 0x0600695B RID: 26971 RVA: 0x00237CA0 File Offset: 0x00235EA0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<global::_PrivateImplementationDetails_.__StaticArrayInitTypeSize_5120>.NativeClassPtr, ref this));
		}
	}
}
